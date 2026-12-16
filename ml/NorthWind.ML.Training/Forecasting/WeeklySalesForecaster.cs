
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Models;

namespace NorthWind.ML.Training.Forecasting;

public class WeeklySalesForecaster
{
    public const int WindowSize = 8;
    public const int SeriesLength = 24;
    public const int ForecastHorizon = 8;
    public const float ConfidenceLevel = 0.95f;
    public const int MinimumTrainingObservations = SeriesLength;

    private readonly MLContext _mlContext;

    public WeeklySalesForecaster(MLContext mlContext)
    {
        _mlContext = mlContext
            ?? throw new ArgumentNullException(nameof(mlContext));
    }

    public ITransformer Train(
        IReadOnlyList<WeeklySalesRecord> trainingRecords)
    {
        WeeklySalesDataValidator.Validate(trainingRecords);

        if (trainingRecords.Count < MinimumTrainingObservations)
        {
            throw new ArgumentException(
                $"SSA requires at least {MinimumTrainingObservations} " +
                "chronological weekly observations.",
                nameof(trainingRecords));
        }

        var trainingData = trainingRecords
            .Select(record => new WeeklySalesModelInput
            {
                WeeklyRevenue = (float)record.WeeklyRevenue
            })
            .ToList();

        if (trainingData.Any(row => !float.IsFinite(row.WeeklyRevenue)))
        {
            throw new ArgumentException(
                "Weekly revenue values must be finite when converted to ML.NET's float input.",
                nameof(trainingRecords));
        }

        // SSA treats this column as an ordered sequence; dates are kept for evaluation,
        // not added as numeric features to the univariate model.
        var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

        var pipeline = _mlContext.Forecasting.ForecastBySsa(
            outputColumnName: nameof(
                WeeklySalesForecastOutput.ForecastedRevenue),

            inputColumnName: nameof(
                WeeklySalesModelInput.WeeklyRevenue),

            windowSize: WindowSize,
            seriesLength: SeriesLength,
            trainSize: trainingData.Count,
            horizon: ForecastHorizon,

            confidenceLevel: ConfidenceLevel,

            confidenceLowerBoundColumn: nameof(
                WeeklySalesForecastOutput.LowerBound),

            confidenceUpperBoundColumn: nameof(
                WeeklySalesForecastOutput.UpperBound)
        );

        return pipeline.Fit(dataView);
    }

    public WeeklySalesForecastOutput Predict(ITransformer model)
    {
        ArgumentNullException.ThrowIfNull(model);

        // The fitted pipeline is wrapped in a stateful time-series engine to request
        // the configured multi-week forecast and its confidence bounds.
        var forecastEngine = model.CreateTimeSeriesEngine<
            WeeklySalesModelInput,
            WeeklySalesForecastOutput>(_mlContext);

        var forecast = forecastEngine.Predict();

        if (forecast.ForecastedRevenue.Length != ForecastHorizon
            || forecast.LowerBound.Length != ForecastHorizon
            || forecast.UpperBound.Length != ForecastHorizon)
        {
            throw new InvalidOperationException(
                $"SSA must return exactly {ForecastHorizon} forecasts and bounds.");
        }

        for (var index = 0; index < ForecastHorizon; index++)
        {
            if (!float.IsFinite(forecast.ForecastedRevenue[index])
                || !float.IsFinite(forecast.LowerBound[index])
                || !float.IsFinite(forecast.UpperBound[index]))
            {
                throw new InvalidOperationException(
                    $"SSA returned a non-finite forecast value at horizon index {index}.");
            }

            if (forecast.LowerBound[index] > forecast.UpperBound[index])
            {
                throw new InvalidOperationException(
                    $"SSA returned an invalid confidence interval at horizon index {index}.");
            }
        }

        return forecast;
    }
}
