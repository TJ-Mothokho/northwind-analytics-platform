
using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Forecasting;
using Microsoft.ML;

var mlContext = new MLContext(seed: 0);

var loader = new WeeklySalesDataLoader();

Console.WriteLine("Loading weekly sales data...");

var records = await loader.LoadAsync();

Console.WriteLine($"Loaded {records.Count} weekly observations.");

// Reserve the final 8 weeks for evaluation.
const int testSize = 8;

var trainingRecords = records
    .Take(records.Count - testSize)
    .ToList();

Console.WriteLine(
    $"Training observations: {trainingRecords.Count}");

Console.WriteLine(
    $"Testing observations: {testSize}");

// Train the forecasting model.
var forecaster = new WeeklySalesForecaster(mlContext);

Console.WriteLine();
Console.WriteLine("Training SSA forecasting model...");

var model = forecaster.Train(trainingRecords);

Console.WriteLine("Model training completed!");

// Generate an 8-week forecast.
Console.WriteLine();
Console.WriteLine("Generating forecast...");

var forecast = forecaster.Predict(model);

Console.WriteLine();
Console.WriteLine("Forecast generated successfully!");

for (var i = 0; i < forecast.ForecastedRevenue.Length; i++)
{
    Console.WriteLine(
        $"Week {i + 1}: " +
        $"{forecast.ForecastedRevenue[i]:N2} " +
        $"(Lower: {forecast.LowerBound[i]:N2}, " +
        $"Upper: {forecast.UpperBound[i]:N2})");
}
