namespace NorthWind.Domain.Entities;

public class CustomerCustomerDemo
{
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerTypeId { get; set; } = string.Empty;

    public Customer? Customer { get; set; }
    public CustomerDemographic? CustomerDemographic { get; set; }
}
