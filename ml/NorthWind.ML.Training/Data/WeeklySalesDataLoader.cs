
using Microsoft.Data.SqlClient;

namespace NorthWind.ML.Training.Data;

public class WeeklySalesDataLoader
{
    private readonly string _connectionString;

    public WeeklySalesDataLoader()
    {
        _connectionString =
            Environment.GetEnvironmentVariable("NORTHWIND_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "NORTHWIND_CONNECTION_STRING environment variable is missing.");
    }

    public async Task<List<WeeklySalesRecord>> LoadAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                CAST(
                    DATEADD(
                        DAY,
                        (DATEDIFF(
                            DAY,
                            '19000101',
                            CAST(o.OrderDate AS DATE)
                        ) / 7) * 7,
                        '19000101'
                    ) AS DATE
                ) AS WeekStartDate,

                SUM(
                    CAST(od.UnitPrice AS DECIMAL(18, 4))
                    * od.Quantity
                    * (1 - CAST(od.Discount AS DECIMAL(9, 4)))
                ) AS WeeklyRevenue,

                COUNT(DISTINCT o.OrderID) AS TotalOrders

            FROM Orders o
            INNER JOIN [Order Details] od
                ON o.OrderID = od.OrderID

            WHERE o.OrderDate IS NOT NULL
            AND o.IsDeleted = 0
            AND od.IsDeleted = 0

            GROUP BY
                DATEADD(
                    DAY,
                    (DATEDIFF(
                        DAY,
                        '19000101',
                        CAST(o.OrderDate AS DATE)
                    ) / 7) * 7,
                    '19000101'
                )

            ORDER BY WeekStartDate;
            """;

        var records = new List<WeeklySalesRecord>();

        await using var connection =
            new SqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new WeeklySalesRecord
            {
                WeekStartDate = reader.GetDateTime(0),
                WeeklyRevenue = reader.GetDecimal(1),
                TotalOrders = reader.GetInt32(2)
            });
        }

        return FillMissingWeeks(records);
    }

    private static List<WeeklySalesRecord> FillMissingWeeks(
        List<WeeklySalesRecord> records)
    {
        if (records.Count == 0)
            return records;

        var recordsByWeek = records.ToDictionary(
            record => record.WeekStartDate.Date);

        var firstWeek = recordsByWeek.Keys.Min();
        var lastWeek = recordsByWeek.Keys.Max();

        var completeRecords = new List<WeeklySalesRecord>();

        for (var week = firstWeek;
             week <= lastWeek;
             week = week.AddDays(7))
        {
            if (recordsByWeek.TryGetValue(week, out var record))
            {
                completeRecords.Add(record);
            }
            else
            {
                completeRecords.Add(new WeeklySalesRecord
                {
                    WeekStartDate = week,
                    WeeklyRevenue = 0m,
                    TotalOrders = 0
                });
            }
        }

        return completeRecords;
    }
}
