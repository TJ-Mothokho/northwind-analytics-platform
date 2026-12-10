namespace NorthWind.Domain.Entities;

public class CustomerDemographic : BaseEntity<string>
{
    public string? CustomerDescription { get; set; }

    public ICollection<CustomerCustomerDemo> Customers { get; set; } = new List<CustomerCustomerDemo>();
}
