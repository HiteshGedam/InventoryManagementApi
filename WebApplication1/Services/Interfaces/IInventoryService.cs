using InventoryManagement.Api.DTOs;

namespace InventoryManagement.Api.Services.Interfaces;

public interface IInventoryService
{
    Task<TransactionResponseDto?> ProcessTransactionAsync(int productId, StockTransactionDto dto);
    Task<List<TransactionResponseDto>> GetAllTransactionsAsync();
    Task<List<TransactionResponseDto>> GetProductTransactionsAsync(int productId);
}
