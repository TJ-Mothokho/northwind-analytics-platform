using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Products;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetProducts(
        CancellationToken cancellationToken)
        => Ok(await productService.GetAllAsync(cancellationToken));

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<ProductReadDto>> GetProductById(
        [FromRoute] int productId,
        CancellationToken cancellationToken)
        => Ok(await productService.GetByIdAsync(productId, cancellationToken));

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetProductsByCategory(
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
        => Ok(await productService.GetByCategoryAsync(categoryId, cancellationToken));

    [HttpGet("by-supplier/{supplierId:int}")]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetProductsBySupplier(
        [FromRoute] int supplierId,
        CancellationToken cancellationToken)
        => Ok(await productService.GetBySupplierAsync(supplierId, cancellationToken));

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetLowStockProducts(
        CancellationToken cancellationToken)
        => Ok(await productService.GetLowStockAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> CreateProduct(
        [FromBody] CreateProductDto dto,
        CancellationToken cancellationToken)
    {
        var created = await productService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetProductById), new { productId = created.Id }, created);
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<ProductReadDto>> UpdateProduct(
        [FromRoute] int productId,
        [FromBody] UpdateProductDto dto,
        CancellationToken cancellationToken)
        => Ok(await productService.UpdateAsync(productId, dto, cancellationToken));

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> DeleteProduct(
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(productId, cancellationToken);
        return NoContent();
    }
}
