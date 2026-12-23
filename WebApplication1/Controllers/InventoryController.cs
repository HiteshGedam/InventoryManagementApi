using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Controllers;

[Route("api")]
[ApiController]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("products/{productId:int}/transactions")]
    public async Task<ActionResult<TransactionResponseDto>> ProcessTransaction(
        int productId,
        StockTransactionDto dto)
    {
        if (productId <= 0)
        {
            return BadRequest(new { message = "Product ID must be greater than zero." });
        }

        try
        {
            var transaction = await _inventoryService.ProcessTransactionAsync(productId, dto);
            return transaction == null
                ? NotFound(new { message = "Product not found." })
                : Ok(transaction);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "The stock changed during the transaction. Please retry." });
        }
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<List<TransactionResponseDto>>> GetAllTransactions()
    {
        return Ok(await _inventoryService.GetAllTransactionsAsync());
    }

    [HttpGet("transactions/product/{productId:int}")]
    public async Task<ActionResult<List<TransactionResponseDto>>> GetProductTransactions(int productId)
    {
        if (productId <= 0)
        {
            return BadRequest(new { message = "Product ID must be greater than zero." });
        }

        return Ok(await _inventoryService.GetProductTransactionsAsync(productId));
    }
}
