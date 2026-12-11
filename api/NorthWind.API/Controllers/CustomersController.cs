using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Customers;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerReadDto>>> GetCustomers(
        CancellationToken cancellationToken)
    {
        var customers = await _customerService.GetAllAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{customerId}")]
    public async Task<ActionResult<CustomerReadDto>> GetCustomerById(
        [FromRoute] string customerId,
        CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetByIdAsync(customerId, cancellationToken);
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerReadDto>> CreateCustomer(
        [FromBody] CreateCustomerDto customerDto,
        CancellationToken cancellationToken)
    {
        var createdCustomer = await _customerService.CreateAsync(customerDto, cancellationToken);
        return CreatedAtAction(
            nameof(GetCustomerById),
            new { customerId = createdCustomer.Id },
            createdCustomer);
    }

    [HttpPut("{customerId}")]
    public async Task<ActionResult<CustomerReadDto>> UpdateCustomer(
        [FromRoute] string customerId,
        [FromBody] UpdateCustomerDto customerDto,
        CancellationToken cancellationToken)
    {
        var updatedCustomer = await _customerService.UpdateAsync(customerId, customerDto, cancellationToken);
        return Ok(updatedCustomer);
    }

    [HttpDelete("{customerId}")]
    public async Task<IActionResult> DeleteCustomer(
        [FromRoute] string customerId,
        CancellationToken cancellationToken)
    {
        await _customerService.DeleteAsync(customerId, cancellationToken);
        return NoContent();
    }
}