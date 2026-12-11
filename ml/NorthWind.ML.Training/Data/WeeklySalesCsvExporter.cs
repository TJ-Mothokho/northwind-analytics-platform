
using System.Globalization;

namespace NorthWind.ML.Training.Data;

public class WeeklySalesCsvExporter
{
    public string Export(
        IReadOnlyCollection<WeeklySalesRecord> records)
    {
        var projectDirectory = Path.Combine(
            Directory.GetCurrentDirectory(),
            "NorthWind.ML.Training");

        var artifactsDirectory = Path.Combine(
            projectDirectory,
            "Artifacts");

        Directory.CreateDirectory(artifactsDirectory);

        var filePath = Path.Combine(
            artifactsDirectory,
            "weekly-sales.csv");

        using var writer = new StreamWriter(filePath, false);

        writer.WriteLine("WeekStartDate,WeeklyRevenue,TotalOrders");

        foreach (var record in records)
        {
            writer.WriteLine(
                $"{record.WeekStartDate:yyyy-MM-dd}," +
                $"{record.WeeklyRevenue.ToString(CultureInfo.InvariantCulture)}," +
                $"{record.TotalOrders}");
        }

        return filePath;
    }
}
