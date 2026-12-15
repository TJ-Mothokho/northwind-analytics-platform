namespace NorthWind.ML.Training.Data;

public static class WeeklySalesDataValidator
{
    public static void Validate(IReadOnlyList<WeeklySalesRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);

        if (records.Count == 0)
        {
            throw new ArgumentException(
                "The weekly sales dataset is empty.",
                nameof(records));
        }

        for (var index = 0; index < records.Count; index++)
        {
            var record = records[index];

            if (record.WeekStartDate.TimeOfDay != TimeSpan.Zero
                || record.WeekStartDate.DayOfWeek != DayOfWeek.Monday)
            {
                throw new ArgumentException(
                    $"Observation {index} does not start at midnight on a Monday.",
                    nameof(records));
            }

            if (record.TotalOrders < 0)
            {
                throw new ArgumentException(
                    $"Observation {index} has a negative order count.",
                    nameof(records));
            }

            if (index > 0
                && record.WeekStartDate != records[index - 1].WeekStartDate.AddDays(7))
            {
                throw new ArgumentException(
                    $"Observations must be in chronological order with no missing weeks. " +
                    $"Check observations {index - 1} and {index}.",
                    nameof(records));
            }
        }
    }
}
