using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Models;
using InventoryManagement.Api.Repositories.Interfaces;
using InventoryManagement.Api.Services.Interfaces;

namespace InventoryManagement.Api.Services;

public class InventoryService : IInventoryService
{
    private readonly IProductRepository _productRepository;
    private readonly ITransactionRepository _transactionRepository;

    public InventoryService(IProductRepository productRepository, ITransactionRepository transactionRepository)
    {
        _productRepository = productRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<TransactionResponseDto?> ProcessTransactionAsync(int productId, StockTransactionDto dto)
    {
        if (!Enum.IsDefined(typeof(TransactionType), dto.TransactionType))
        {
            throw new ArgumentException("Invalid transaction type.");
        }

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
        {
            return null;
        }

        if (dto.TransactionType == TransactionType.Buy)
        {
            if (product.StockQuantity > int.MaxValue - dto.Quantity)
            {
                throw new ArgumentException("Stock quantity limit exceeded.");
            }

            product.StockQuantity += dto.Quantity;
        }
        else
        {
            if (dto.Quantity > product.StockQuantity)
            {
                throw new InvalidOperationException("Insufficient stock available.");
            }

            product.StockQuantity -= dto.Quantity;
        }

        var transaction = new ProductTransaction
        {
            ProductId = product.Id,
            Product = product,
            TransactionType = dto.TransactionType,
            Quantity = dto.Quantity,
            UnitPrice = product.Price,
            Remarks = dto.Remarks?.Trim(),
            TransactionDate = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction);
        await _productRepository.SaveChangesAsync();

        return MapToDto(transaction, product.Name);
    }

    public async Task<List<TransactionResponseDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        return transactions.Select(t => MapToDto(t, t.Product.Name)).ToList();
    }

    public async Task<List<TransactionResponseDto>> GetProductTransactionsAsync(int productId)
    {
        var transactions = await _transactionRepository.GetByProductIdAsync(productId);
        return transactions.Select(t => MapToDto(t, t.Product.Name)).ToList();
    }

    private static TransactionResponseDto MapToDto(ProductTransaction transaction, string productName)
    {
        return new TransactionResponseDto
        {
            Id = transaction.Id,
            ProductId = transaction.ProductId,
            ProductName = productName,
            TransactionType = transaction.TransactionType,
            Quantity = transaction.Quantity,
            UnitPrice = transaction.UnitPrice,
            TotalAmount = transaction.UnitPrice * transaction.Quantity,
            Remarks = transaction.Remarks,
            TransactionDate = transaction.TransactionDate
        };
    }
}
