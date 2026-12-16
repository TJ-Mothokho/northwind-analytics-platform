using Microsoft.ML;
using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Evaluation;
using NorthWind.ML.Training.Forecasting;

var mlContext = new MLContext(seed: 0);
var loader = new WeeklySalesDataLoader();

Console.WriteLine("Loading weekly Northwind sales...");
var records = await loader.LoadAsync();
WeeklySalesDataValidator.Validate(records);

Console.WriteLine();
Console.WriteLine($"Weekly observations: {records.Count}");
Console.WriteLine(
    $"Date range: {records[0].WeekStartDate:yyyy-MM-dd} to " +
    $"{records[^1].WeekStartDate:yyyy-MM-dd}");
Console.WriteLine(
    $"Total observed revenue: {records.Sum(record => record.WeeklyRevenue):C}");
Console.WriteLine(
    "Missing weeks within this range are represented as zero revenue and zero orders.");

var forecaster = new WeeklySalesForecaster(mlContext);
var split = ForecastEvaluator.SplitChronologically(
    records,
    WeeklySalesForecaster.ForecastHorizon,
    WeeklySalesForecaster.MinimumTrainingObservations);

Console.WriteLine();
Console.WriteLine("Chronological holdout evaluation");
Console.WriteLine(
    $"Training: {split.TrainingRecords.Count} weeks, " +
    $"{split.TrainingRecords[0].WeekStartDate:yyyy-MM-dd} through " +
    $"{split.TrainingRecords[^1].WeekStartDate:yyyy-MM-dd}");
Console.WriteLine(
    $"Holdout:  {split.TestRecords.Count} weeks, " +
    $"{split.TestRecords[0].WeekStartDate:yyyy-MM-dd} through " +
    $"{split.TestRecords[^1].WeekStartDate:yyyy-MM-dd}");

var ssaModel = forecaster.Train(split.TrainingRecords);
var ssaForecast = forecaster.Predict(ssaModel);
var evaluations = new List<ModelEvaluation>
{
    ForecastEvaluator.EvaluatePredictions(
        "SSA",
        split.TestRecords,
        ssaForecast.ForecastedRevenue.Select(value => (double)value).ToArray(),
        ssaForecast.LowerBound.Select(value => (double)value).ToArray(),
        ssaForecast.UpperBound.Select(value => (double)value).ToArray())
};

var naivePredictions = ForecastEvaluator.CreateNaiveForecast(
    split.TrainingRecords,
    split.TestRecords.Count);
evaluations.Add(ForecastEvaluator.EvaluatePredictions(
    "Naive",
    split.TestRecords,
    naivePredictions));

if (ForecastEvaluator.TryCreateSeasonalNaiveForecast(
        split.TrainingRecords,
        split.TestRecords.Count,
        out var seasonalPredictions,
        out var seasonalUnavailableReason))
{
    evaluations.Add(ForecastEvaluator.EvaluatePredictions(
        "Seasonal naive",
        split.TestRecords,
        seasonalPredictions));
}
else
{
    Console.WriteLine();
    Console.WriteLine($"Seasonal naive unavailable: {seasonalUnavailableReason}");
}

PrintHoldoutForecast(evaluations[0]);
PrintModelComparison(evaluations);

Console.WriteLine();
Console.WriteLine("Rolling-origin SSA backtest");
var backtest = ForecastEvaluator.RunRollingOriginBacktest(records, forecaster);
if (backtest.IsAvailable)
{
    Console.WriteLine(
        $"Origins: {backtest.FoldCount}; forecast instances: " +
        $"{backtest.Metrics!.ObservationCount}. Origins use expanding training " +
        "history and eight-week forecast blocks; the final origin is included.");
    PrintMetrics("SSA backtest", backtest.Metrics);

    if (backtest.IntervalCoverage is not null)
    {
        PrintIntervalCoverage("Backtest", backtest.IntervalCoverage);
        var belowNominal = backtest.FoldIntervalCoverages.Count(
            coverage => coverage.CoveragePercentage
                < WeeklySalesForecaster.ConfidenceLevel * 100d);
        Console.WriteLine(
            $"Folds below nominal {WeeklySalesForecaster.ConfidenceLevel:P0} coverage: " +
            $"{belowNominal}/{backtest.FoldCount}.");
    }
}
else
{
    Console.WriteLine(backtest.UnavailableReason);
}

Console.WriteLine();
Console.WriteLine("Final eight-week forecast (trained on all available history)");
var finalModel = forecaster.Train(records);
var finalForecast = forecaster.Predict(finalModel);
for (var index = 0; index < WeeklySalesForecaster.ForecastHorizon; index++)
{
    var forecastDate = records[^1].WeekStartDate.AddDays(7 * (index + 1));
    Console.WriteLine(
        $"{forecastDate:yyyy-MM-dd}  " +
        $"Revenue {finalForecast.ForecastedRevenue[index],12:N2}  " +
        $"{WeeklySalesForecaster.ConfidenceLevel:P0} interval " +
        $"[{finalForecast.LowerBound[index]:N2}, " +
        $"{finalForecast.UpperBound[index]:N2}]");
}

static void PrintHoldoutForecast(ModelEvaluation evaluation)
{
    Console.WriteLine();
    Console.WriteLine("SSA holdout predictions");
    Console.WriteLine(
        $"{"Week start",-12} {"Actual",12} {"Predicted",12} {"Abs error",12} " +
        $"{"Lower bound",12} {"Upper bound",12}");

    foreach (var point in evaluation.Predictions)
    {
        Console.WriteLine(
            $"{point.WeekStartDate:yyyy-MM-dd} " +
            $"{point.ActualRevenue,12:N2} " +
            $"{point.PredictedRevenue,12:N2} " +
            $"{point.AbsoluteError,12:N2} " +
            $"{point.LowerBound!.Value,12:N2} " +
            $"{point.UpperBound!.Value,12:N2}");
    }

    if (evaluation.IntervalCoverage is not null)
    {
        PrintIntervalCoverage("SSA holdout", evaluation.IntervalCoverage);
    }
}

static void PrintModelComparison(IReadOnlyList<ModelEvaluation> evaluations)
{
    Console.WriteLine();
    Console.WriteLine("Holdout model comparison (lower is better)");
    Console.WriteLine(
        $"{"Model",-18} {"Weeks",8} {"MAE",14} {"RMSE",14} {"WAPE",12}");

    foreach (var evaluation in evaluations)
    {
        var wape = evaluation.Metrics.WapePercentage.HasValue
            ? $"{evaluation.Metrics.WapePercentage.Value:N2}%"
            : "undefined";

        Console.WriteLine(
            $"{evaluation.ModelName,-18} " +
            $"{evaluation.Metrics.ObservationCount,8} " +
            $"{evaluation.Metrics.Mae,14:N2} " +
            $"{evaluation.Metrics.Rmse,14:N2} " +
            $"{wape,12}");
    }

    var bestByMae = evaluations.MinBy(evaluation => evaluation.Metrics.Mae)!;
    Console.WriteLine(
        $"Lowest holdout MAE: {bestByMae.ModelName}. This describes only these " +
        $"{bestByMae.Metrics.ObservationCount} weeks; it is not proof of future performance.");
}

static void PrintMetrics(string label, ForecastMetrics metrics)
{
    var wape = metrics.WapePercentage.HasValue
        ? $"{metrics.WapePercentage.Value:N2}%"
        : "undefined (all actual revenues are zero)";

    Console.WriteLine(
        $"{label}: MAE {metrics.Mae:N2}, RMSE {metrics.Rmse:N2}, WAPE {wape}");
}

static void PrintIntervalCoverage(string label, IntervalCoverage coverage)
{
    Console.WriteLine(
        $"{label} interval coverage: {coverage.CoveredCount}/{coverage.ObservationCount} " +
        $"({coverage.CoveragePercentage:N2}%); mean interval width " +
        $"{coverage.MeanIntervalWidth:N2}.");
    Console.WriteLine(
        "Observed coverage is a diagnostic, not a guarantee of future coverage.");

    if (coverage.CoveragePercentage
        < WeeklySalesForecaster.ConfidenceLevel * 100d)
    {
        Console.WriteLine(
            "Coverage is below the nominal level; intervals may be too narrow " +
            "for these historical cases.");
    }
    else
    {
        Console.WriteLine(
            "Coverage is at or above the nominal level; review mean width as well. " +
            "High coverage alone does not establish that intervals are too wide.");
    }
}
