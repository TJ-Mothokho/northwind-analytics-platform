using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Forecasting;
using NorthWind.ML.Training.Models;

namespace NorthWind.ML.Training.Evaluation;

public static class ForecastEvaluator
{
    private const int SeasonalPeriodWeeks = 52;

    public static ChronologicalSplit SplitChronologically(
        IReadOnlyList<WeeklySalesRecord> records,
        int testSize,
        int minimumTrainingSize)
    {
        WeeklySalesDataValidator.Validate(records);

        if (testSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(testSize),
                "The test size must be greater than zero.");
        }

        if (minimumTrainingSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumTrainingSize),
                "The minimum training size must be greater than zero.");
        }

        if (records.Count < minimumTrainingSize + testSize)
        {
            throw new ArgumentException(
                $"At least {minimumTrainingSize + testSize} observations are required " +
                $"to keep {testSize} holdout weeks and {minimumTrainingSize} training weeks.",
                nameof(records));
        }

        var trainingCount = records.Count - testSize;

        return new ChronologicalSplit(
            records.Take(trainingCount).ToArray(),
            records.Skip(trainingCount).ToArray());
    }

    public static ForecastMetrics CalculateMetrics(
        IReadOnlyList<double> actuals,
        IReadOnlyList<double> predictions)
    {
        ArgumentNullException.ThrowIfNull(actuals);
        ArgumentNullException.ThrowIfNull(predictions);

        if (actuals.Count == 0)
        {
            throw new ArgumentException(
                "At least one actual value is required.",
                nameof(actuals));
        }

        if (actuals.Count != predictions.Count)
        {
            throw new ArgumentException(
                "Actual and predicted values must have the same number of observations.",
                nameof(predictions));
        }

        var absoluteErrorTotal = 0d;
        var squaredErrorTotal = 0d;
        var absoluteActualTotal = 0d;

        for (var index = 0; index < actuals.Count; index++)
        {
            var actual = actuals[index];
            var prediction = predictions[index];

            if (!double.IsFinite(actual) || !double.IsFinite(prediction))
            {
                throw new ArgumentException(
                    $"Actual and predicted values must be finite (index {index}).");
            }

            var error = prediction - actual;
            absoluteErrorTotal += Math.Abs(error);
            squaredErrorTotal += error * error;
            absoluteActualTotal += Math.Abs(actual);
        }

        var mae = absoluteErrorTotal / actuals.Count;
        var rmse = Math.Sqrt(squaredErrorTotal / actuals.Count);
        double? wape = absoluteActualTotal == 0
            ? null
            : absoluteErrorTotal / absoluteActualTotal * 100d;

        if (!double.IsFinite(mae) || !double.IsFinite(rmse)
            || (wape.HasValue && !double.IsFinite(wape.Value)))
        {
            throw new ArgumentException(
                "The supplied values produce non-finite evaluation metrics.");
        }

        return new ForecastMetrics(actuals.Count, mae, rmse, wape);
    }

    public static double[] CreateNaiveForecast(
        IReadOnlyList<WeeklySalesRecord> trainingRecords,
        int horizon)
    {
        WeeklySalesDataValidator.Validate(trainingRecords);

        if (horizon <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(horizon),
                "The forecast horizon must be greater than zero.");
        }

        var latestRevenue = (double)trainingRecords[^1].WeeklyRevenue;
        return Enumerable.Repeat(latestRevenue, horizon).ToArray();
    }

    public static bool TryCreateSeasonalNaiveForecast(
        IReadOnlyList<WeeklySalesRecord> trainingRecords,
        int horizon,
        out double[] predictions,
        out string? unavailableReason)
    {
        WeeklySalesDataValidator.Validate(trainingRecords);

        if (horizon <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(horizon),
                "The forecast horizon must be greater than zero.");
        }

        predictions = [];
        unavailableReason = null;

        if (horizon > SeasonalPeriodWeeks
            || trainingRecords.Count < SeasonalPeriodWeeks)
        {
            unavailableReason =
                $"Seasonal naive requires at least {SeasonalPeriodWeeks} weeks " +
                "of history, and cannot forecast more than one seasonal period.";
            return false;
        }

        predictions = Enumerable.Range(0, horizon)
            // Offset each future week by 52 observations to look up its prior-year value.
            .Select(step =>
                (double)trainingRecords[trainingRecords.Count + step - SeasonalPeriodWeeks].WeeklyRevenue)
            .ToArray();

        return true;
    }

    public static ModelEvaluation EvaluatePredictions(
        string modelName,
        IReadOnlyList<WeeklySalesRecord> actualRecords,
        IReadOnlyList<double> predictions,
        IReadOnlyList<double>? lowerBounds = null,
        IReadOnlyList<double>? upperBounds = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        WeeklySalesDataValidator.Validate(actualRecords);
        ArgumentNullException.ThrowIfNull(predictions);

        if (predictions.Count != actualRecords.Count)
        {
            throw new ArgumentException(
                "The prediction count must match the number of actual observations.",
                nameof(predictions));
        }

        if ((lowerBounds is null) != (upperBounds is null))
        {
            throw new ArgumentException(
                "Lower and upper bounds must either both be supplied or both be omitted.");
        }

        var actualValues = actualRecords
            .Select(record => (double)record.WeeklyRevenue)
            .ToArray();

        var metrics = CalculateMetrics(actualValues, predictions);
        IntervalCoverage? intervalCoverage = null;

        if (lowerBounds is not null && upperBounds is not null)
        {
            intervalCoverage = CalculateIntervalCoverage(
                actualValues,
                lowerBounds,
                upperBounds);
        }

        var points = actualRecords
            .Select((actual, index) => new ForecastPrediction(
                actual.WeekStartDate,
                (double)actual.WeeklyRevenue,
                predictions[index],
                Math.Abs(predictions[index] - (double)actual.WeeklyRevenue),
                lowerBounds?[index],
                upperBounds?[index]))
            .ToArray();

        return new ModelEvaluation(
            modelName,
            metrics,
            points,
            intervalCoverage);
    }

    public static IntervalCoverage CalculateIntervalCoverage(
        IReadOnlyList<double> actuals,
        IReadOnlyList<double> lowerBounds,
        IReadOnlyList<double> upperBounds)
    {
        ArgumentNullException.ThrowIfNull(actuals);
        ArgumentNullException.ThrowIfNull(lowerBounds);
        ArgumentNullException.ThrowIfNull(upperBounds);

        if (actuals.Count == 0
            || actuals.Count != lowerBounds.Count
            || actuals.Count != upperBounds.Count)
        {
            throw new ArgumentException(
                "Actual values and both interval bounds must have the same non-zero length.");
        }

        var coveredCount = 0;
        var totalWidth = 0d;

        for (var index = 0; index < actuals.Count; index++)
        {
            var actual = actuals[index];
            var lower = lowerBounds[index];
            var upper = upperBounds[index];

            if (!double.IsFinite(actual)
                || !double.IsFinite(lower)
                || !double.IsFinite(upper)
                || lower > upper)
            {
                throw new ArgumentException(
                    $"Actual values and bounds must be finite and ordered (index {index}).");
            }

            if (actual >= lower && actual <= upper)
            {
                coveredCount++;
            }

            totalWidth += upper - lower;
            if (!double.IsFinite(totalWidth))
            {
                throw new ArgumentException(
                    "The supplied bounds produce a non-finite mean interval width.");
            }
        }

        return new IntervalCoverage(
            coveredCount,
            actuals.Count,
            coveredCount * 100d / actuals.Count,
            totalWidth / actuals.Count);
    }

    public static IReadOnlyList<int> GetRollingOrigins(
        int observationCount,
        int minimumTrainingSize,
        int horizon)
    {
        if (observationCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(observationCount));
        }

        if (minimumTrainingSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumTrainingSize));
        }

        if (horizon <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(horizon));
        }

        var origins = new List<int>();
        var finalOrigin = observationCount - horizon;

        for (var origin = minimumTrainingSize;
             origin <= finalOrigin;
             origin += horizon)
        {
            origins.Add(origin);
        }

        // Include the latest possible origin if the regular horizon-sized steps do not reach it.
        if (origins.Count > 1 && origins[^1] != finalOrigin)
        {
            origins.Add(finalOrigin);
        }

        return origins;
    }

    public static RollingOriginBacktestResult RunRollingOriginBacktest(
        IReadOnlyList<WeeklySalesRecord> records,
        WeeklySalesForecaster forecaster)
    {
        WeeklySalesDataValidator.Validate(records);
        ArgumentNullException.ThrowIfNull(forecaster);

        var origins = GetRollingOrigins(
            records.Count,
            WeeklySalesForecaster.MinimumTrainingObservations,
            WeeklySalesForecaster.ForecastHorizon);

        if (origins.Count < 2)
        {
            return RollingOriginBacktestResult.Unavailable(
                "At least two complete forecast origins are required. " +
                $"With the current SSA settings, this means at least " +
                $"{WeeklySalesForecaster.MinimumTrainingObservations + 2 * WeeklySalesForecaster.ForecastHorizon} " +
                "weekly observations.");
        }

        var allPredictions = new List<ForecastPrediction>();
        var allActuals = new List<double>();
        var allForecasts = new List<double>();
        var allLowerBounds = new List<double>();
        var allUpperBounds = new List<double>();
        var foldIntervalCoverages = new List<IntervalCoverage>();

        foreach (var origin in origins)
        {
            var trainingRecords = records.Take(origin).ToArray();
            var actualRecords = records
                .Skip(origin)
                .Take(WeeklySalesForecaster.ForecastHorizon)
                .ToArray();

            var model = forecaster.Train(trainingRecords);
            var forecast = forecaster.Predict(model);
            var foldEvaluation = EvaluatePredictions(
                "SSA",
                actualRecords,
                forecast.ForecastedRevenue.Select(value => (double)value).ToArray(),
                forecast.LowerBound.Select(value => (double)value).ToArray(),
                forecast.UpperBound.Select(value => (double)value).ToArray());

            allPredictions.AddRange(foldEvaluation.Predictions);
            foldIntervalCoverages.Add(foldEvaluation.IntervalCoverage!);
            allActuals.AddRange(actualRecords.Select(
                record => (double)record.WeeklyRevenue));
            allForecasts.AddRange(forecast.ForecastedRevenue.Select(
                value => (double)value));
            allLowerBounds.AddRange(forecast.LowerBound.Select(
                value => (double)value));
            allUpperBounds.AddRange(forecast.UpperBound.Select(
                value => (double)value));
        }

        return new RollingOriginBacktestResult(
            origins.Count,
            allPredictions,
            CalculateMetrics(allActuals, allForecasts),
            CalculateIntervalCoverage(allActuals, allLowerBounds, allUpperBounds),
            foldIntervalCoverages,
            null);
    }
}

public sealed record ChronologicalSplit(
    IReadOnlyList<WeeklySalesRecord> TrainingRecords,
    IReadOnlyList<WeeklySalesRecord> TestRecords);

public sealed record ForecastMetrics(
    int ObservationCount,
    double Mae,
    double Rmse,
    double? WapePercentage);

public sealed record ForecastPrediction(
    DateTime WeekStartDate,
    double ActualRevenue,
    double PredictedRevenue,
    double AbsoluteError,
    double? LowerBound,
    double? UpperBound);

public sealed record IntervalCoverage(
    int CoveredCount,
    int ObservationCount,
    double CoveragePercentage,
    double MeanIntervalWidth);

public sealed record ModelEvaluation(
    string ModelName,
    ForecastMetrics Metrics,
    IReadOnlyList<ForecastPrediction> Predictions,
    IntervalCoverage? IntervalCoverage);

public sealed record RollingOriginBacktestResult(
    int FoldCount,
    IReadOnlyList<ForecastPrediction> Predictions,
    ForecastMetrics? Metrics,
    IntervalCoverage? IntervalCoverage,
    IReadOnlyList<IntervalCoverage> FoldIntervalCoverages,
    string? UnavailableReason)
{
    public bool IsAvailable => Metrics is not null;

    public static RollingOriginBacktestResult Unavailable(string reason) =>
        new(0, [], null, null, [], reason);
}
