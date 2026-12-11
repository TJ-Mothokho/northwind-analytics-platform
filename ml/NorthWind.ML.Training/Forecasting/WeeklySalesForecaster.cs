
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Models;

namespace NorthWind.ML.Training.Forecasting;

public class WeeklySalesForecaster
{
    private const int WindowSize = 8;
    private const int SeriesLength = 24;
    private const int ForecastHorizon = 8;

    private readonly MLContext _mlContext;

    public WeeklySalesForecaster(MLContext mlContext)
    {
        _mlContext = mlContext;
    }

    public ITransformer Train(
        IReadOnlyCollection<WeeklySalesRecord> trainingRecords)
    {
        if (trainingRecords.Count <= WindowSize * 2)
        {
            throw new ArgumentException(
                "Insufficient observations for SSA model training.",
                nameof(trainingRecords));
        }

        var trainingData = trainingRecords
            .OrderBy(record => record.WeekStartDate)
            .Select(record => new WeeklySalesModelInput
            {
                WeeklyRevenue = (float)record.WeeklyRevenue
            })
            .ToList();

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

            confidenceLevel: 0.95f,

            confidenceLowerBoundColumn: nameof(
                WeeklySalesForecastOutput.LowerBound),

            confidenceUpperBoundColumn: nameof(
                WeeklySalesForecastOutput.UpperBound)
        );

        return pipeline.Fit(dataView);
    }

    public WeeklySalesForecastOutput Predict(ITransformer model)
    {
        var forecastEngine = model.CreateTimeSeriesEngine<
            WeeklySalesModelInput,
            WeeklySalesForecastOutput>(_mlContext);

        return forecastEngine.Predict();
    }
}
