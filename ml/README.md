# Weekly sales forecasting with ML.NET

## Project overview

This project uses ML.NET to forecast Northwind's **total sales revenue per week**. A weekly forecast can help a business plan inventory, staffing, and cash flow, but a forecast is useful only when its errors are measured against data that the model did not train on.

The application currently trains a Singular Spectrum Analysis (SSA) model and forecasts eight weeks ahead. It also compares SSA with a naive forecast and, when enough history exists, a seasonal naive forecast. It reports holdout metrics, runs rolling-origin backtesting, and measures how often SSA's forecast intervals contained the observed revenue.

The SQL Server data is loaded when the application runs. The checked-in `Artifacts/weekly-sales.csv` is a snapshot (97 weekly rows from 1996-07-01 through 1998-05-04); it is not currently an input source for the application. The SQL database may now contain a different range or number of observations. No results in this README claim that the current database model has been run or validated.

## Architecture and data flow

```text
SQL Server Northwind
        |
        v
WeeklySalesDataLoader -- group active order lines into Monday-start weeks
        |
        v
WeeklySalesRecord list -- validate chronological, consecutive weekly dates
        |
        +--> final 8 weeks held out
        |       |
        |       +--> train SSA using earlier weeks only --> predict holdout
        |       +--> naive and seasonal naive predictions
        |       +--> compare errors and interval coverage
        |
        +--> rolling-origin SSA backtest (earlier prefix at each origin)
        |
        +--> train a fresh SSA model on all observations --> future 8 weeks
```

| File or type | Responsibility |
| --- | --- |
| `Data/WeeklySalesDataLoader.cs` | Queries active Northwind orders and order details, calculates weekly revenue, and fills gaps between observed weeks. |
| `Data/WeeklySalesRecord.cs` | Holds a week's start date, revenue, and distinct order count. |
| `Data/WeeklySalesDataValidator.cs` | Checks that records are non-empty, start on Mondays, and are in chronological order with no gaps. |
| `Forecasting/WeeklySalesForecaster.cs` | Defines the shared SSA settings, trains the ML.NET pipeline, generates forecasts, and checks the output length and values. |
| `Models/WeeklySalesModelInput.cs` | Supplies the weekly revenue series as ML.NET's `float` input. |
| `Models/WeeklySalesForecastOutput.cs` | Receives forecast values and their lower and upper bounds from ML.NET. |
| `Evaluation/ForecastEvaluator.cs` | Splits training from holdout data, calculates metrics and baselines, evaluates intervals, and orchestrates rolling-origin backtests. |
| `Program.cs` | Runs the database-to-forecast workflow and prints holdout results, backtest summaries, and the final future forecast. |
| `NorthWind.ML.Training.Tests/Program.cs` | Runs dependency-free, deterministic checks of the evaluation logic without connecting to SQL Server or fitting SSA models. |

## Data and weekly revenue

`WeeklySalesDataLoader` reads from SQL Server's `Orders` and `[Order Details]` tables. For each order line, revenue is calculated as:

```text
UnitPrice * Quantity * (1 - Discount)
```

The line amounts are summed per week. The query excludes rows where `Orders.IsDeleted` or `[Order Details].IsDeleted` is not zero, and ignores orders without an `OrderDate`. The order count is the number of distinct active orders in each week; it is not used as a model feature.

Weeks begin on Monday. The SQL query anchors week arithmetic to 1900-01-01 (a Monday), so the week boundary does not depend on SQL Server's `DATEFIRST` session setting. Missing weeks **between** the earliest and latest observed weeks are inserted with zero revenue and zero orders. The first and last weeks can be partial weeks; they are not automatically removed.

The included `weekly-sales-boundary-diagnostics.sql` uses the same date formula and soft-delete filters. It can help a developer inspect whether the range's boundary weeks have partial coverage. The historical Northwind sample is small and spans less than two years in the checked-in snapshot, which limits the evidence for long-term annual seasonality.

## Forecasting concepts and configuration

**Time-series forecasting** uses the order and spacing of earlier observations to estimate later values. Because these are weekly values, their dates must remain chronological and consecutive; missing buckets are made explicit instead of compressing time.

**SSA (Singular Spectrum Analysis)** decomposes a univariate series into components such as trend and repeating structure, then extrapolates those components. In ML.NET, `ForecastBySsa` is fitted to the ordered revenue column and `CreateTimeSeriesEngine(...).Predict()` produces a fixed-size forecast. SSA does not use customer, product, or order-count features in this project.

The current settings live together in `WeeklySalesForecaster`:

| Setting | Value | Meaning |
| --- | ---: | --- |
| Window size | 8 weeks | SSA's lag/window length for extracting patterns from the series. |
| Series length | 24 weeks | The configured SSA series-length setting, used with the window size to model series structure. It is also the minimum accepted training history in this application. |
| Forecast horizon | 8 weeks | The number of future observations returned by every SSA fit. |
| Confidence level | 95% | The nominal confidence level used by ML.NET to create lower and upper forecast bounds. |

The bounds are model-produced uncertainty estimates, **not a promise** that 95% of future sales will be inside them. Coverage is measured empirically on holdout and backtest predictions; the backtest also reports how many individual origins fall below nominal coverage. Average interval width is reported as a measure of how broad the intervals are. Low coverage can indicate intervals that are too narrow on those historical cases; high coverage alone cannot show whether intervals are too wide without a domain-specific tolerance. An eight-week holdout alone is too small to establish reliable calibration.

## Training, holdout, and baselines

The last eight weeks form a **chronological holdout**. SSA is fitted only to the earlier training rows; it does not see holdout revenue. Predictions are aligned to the actual dates and compared week by week. This separation is necessary to approximate the real task of forecasting values not used to fit the model. The final future forecast is a separate fit using all available weeks after historical evaluation is complete.

Two simple baselines help answer whether SSA adds value:

- **Naive** repeats the last observed training week's revenue for every forecast week.
- **Seasonal naive** uses the revenue from 52 weeks earlier for each forecast week. It is reported as unavailable if that prior-year observation is not in the training data (or the requested horizon exceeds one seasonal period).

Both baselines use the same training prefix and the same eight holdout actuals as SSA. A model producing eight numbers is not evidence that it predicts well; compare its errors with these simple alternatives.

## Evaluation metrics

All metrics are calculated over aligned actual and predicted weekly revenues:

- **MAE (Mean Absolute Error)** is the average absolute difference. It is easy to interpret in revenue units and treats each miss linearly. For actuals `[100, 200]` and predictions `[90, 240]`, the absolute errors are 10 and 40, so MAE is 25.
- **RMSE (Root Mean Squared Error)** is the square root of the average squared difference. With the same values, RMSE is `sqrt((10^2 + 40^2) / 2)`, approximately 29.15. Squaring makes larger misses count more heavily than MAE.
- **WAPE (Weighted Absolute Percentage Error)** is `sum(abs(actual - prediction)) / sum(abs(actual)) * 100`. For the example it is `50 / 300 * 100`, approximately 16.67%. WAPE can include weeks whose actual value is zero as long as the total absolute actual revenue is non-zero. If **all** actuals are zero, its denominator is zero and WAPE is reported as undefined rather than substituting a value.

The console compares SSA and both available baselines on the holdout. The lowest holdout MAE is identified as a descriptive result for those weeks, not a guarantee of which model will perform best later.

## Rolling-origin backtesting

One holdout covers just one eight-week period. Rolling-origin backtesting provides additional historical forecast periods:

1. Start with the minimum 24-week training prefix required by the configured SSA model.
2. Fit a new model using only observations before that origin.
3. Forecast the next eight weeks and compare those predictions with the corresponding actuals.
4. Advance the origin by eight weeks and repeat, also including the latest possible origin when the regular steps do not reach it.
5. Aggregate errors and interval coverage over all forecast instances.

Training windows expand over time; future rows are never included in an earlier origin's fit. The final added origin can overlap the preceding forecast block, so the aggregate count is **forecast instances**, not unique calendar weeks. At least two complete origins are needed to report a backtest; with 24 minimum training weeks and an eight-week horizon this requires at least 40 observations. With fewer observations, the application explains why it cannot provide multiple backtest origins.

## Running the application

### Prerequisites

- .NET 10 SDK.
- Access to a SQL Server database containing the Northwind `Orders` and `[Order Details]` tables with `IsDeleted` columns.
- Network access and database permissions appropriate for reading those tables.

Set `NORTHWIND_CONNECTION_STRING` in the process environment; do not put credentials in source code, command history, or committed files. For example, use your shell's environment-variable mechanism or a local, untracked secrets manager. The program fails with a clear message if this variable is missing.

From the repository root:

```bash
dotnet run --project ml/NorthWind.ML.Training/NorthWind.ML.Training.csproj
```

The checked-in CSV file is an exported artifact, not an offline loader. Offline CSV input is not implemented; adding it would require a reader and its own input validation.

### Evaluation logic tests

The test runner uses only the .NET SDK and the project reference; it does not need SQL Server or additional test packages:

```bash
dotnet run --project ml/NorthWind.ML.Training.Tests/NorthWind.ML.Training.Tests.csproj
```

These deterministic checks cover metric calculations, zero-actual behavior, baseline values, chronological holdout boundaries, rolling-origin boundaries, interval coverage, and invalid inputs. They do not execute ML.NET's SSA native forecasting engine or establish target-environment runtime compatibility.

## Current limitations and local verification

- The checked-in CSV has 97 rows covering 1996-07-01 through 1998-05-04. It is a historical artifact, not a guarantee of the current SQL dataset's size or date range.
- Less than two years of weekly history offers limited evidence about annual seasonality. Seasonal naive is a comparison baseline, not a claim that yearly patterns are stable.
- SSA is a univariate model over total weekly revenue. It does not explain causes, account for product/customer mix, or treat unusual high-revenue weeks specially.
- Boundary weeks may contain only part of a week of sales; inspect them before drawing conclusions. Interior weeks with no observed active sales are represented as zero.
- This environment's prior Linux SSA native dependency issue (`MklImports` / `libiomp5.so`) has not been investigated or resolved. Build/static checks and the deterministic evaluation tests cannot confirm that SSA will run on a particular machine.
- No live SQL query, SSA execution, or validation against current database observations is claimed here. Run the application in the target environment and review its holdout and backtest results before relying on its future forecast.
