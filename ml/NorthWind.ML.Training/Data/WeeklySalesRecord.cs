
namespace NorthWind.ML.Training.Data
{
    public class WeeklySalesRecord
    {
        public DateTime WeekStartDate { get; set; }
        public decimal WeeklyRevenue { get; set; }
        public int TotalOrders { get; set; }
    }
}