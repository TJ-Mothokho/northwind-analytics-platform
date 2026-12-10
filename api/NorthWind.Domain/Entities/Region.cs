namespace NorthWind.Domain.Entities;

public class Region : BaseEntity
{
    public string RegionDescription { get; set; } = string.Empty;

    public ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
