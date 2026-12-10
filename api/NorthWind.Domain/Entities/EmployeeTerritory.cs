namespace NorthWind.Domain.Entities;

public class EmployeeTerritory
{
    public int EmployeeId { get; set; }
    public string TerritoryId { get; set; } = string.Empty;

    public Employee? Employee { get; set; }
    public Territory? Territory { get; set; }
}
