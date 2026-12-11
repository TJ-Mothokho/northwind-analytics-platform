
using Microsoft.ML.Data;

namespace NorthWind.ML.Training.Models;

public class WeeklySalesForecastOutput
{
    [ColumnName("ForecastedRevenue")]
    public float[] ForecastedRevenue { get; set; } = [];

    [ColumnName("LowerBound")]
    public float[] LowerBound { get; set; } = [];

    [ColumnName("UpperBound")]
    public float[] UpperBound { get; set; } = [];
}
