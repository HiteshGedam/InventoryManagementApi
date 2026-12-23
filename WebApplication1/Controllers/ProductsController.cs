using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        return Ok(await _productService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Product ID must be greater than zero." });
        }

        var product = await _productService.GetByIdAsync(id);
        return product == null
            ? NotFound(new { message = "Product not found." })
            : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
    {
        var product = await _productService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Product ID must be greater than zero." });
        }

        try
        {
            var product = await _productService.UpdateAsync(id, dto);
            return product == null
                ? NotFound(new { message = "Product not found." })
                : Ok(product);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "The product changed during the update. Please retry." });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Product ID must be greater than zero." });
        }

        try
        {
            var deleted = await _productService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = "Product not found." });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
