namespace NorthWind.Domain.Entities;

public class Territory : BaseEntity<string>
{
    public string TerritoryDescription { get; set; } = string.Empty;
    public int RegionId { get; set; }

    public Region? Region { get; set; }
    public ICollection<EmployeeTerritory> Employees { get; set; } = new List<EmployeeTerritory>();
}
