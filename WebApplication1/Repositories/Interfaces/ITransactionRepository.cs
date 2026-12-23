using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Repositories.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(ProductTransaction transaction);
    Task<List<ProductTransaction>> GetAllAsync();
    Task<List<ProductTransaction>> GetByProductIdAsync(int productId);
}
