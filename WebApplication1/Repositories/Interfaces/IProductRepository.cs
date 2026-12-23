using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
    Task<bool> HasTransactionsAsync(int productId);
    Task SaveChangesAsync();
}
