using InventoryManagement.Api.Data;
using InventoryManagement.Api.Models;
using InventoryManagement.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ProductTransaction transaction)
    {
        await _context.ProductTransactions.AddAsync(transaction);
    }

    public async Task<List<ProductTransaction>> GetAllAsync()
    {
        return await _context.ProductTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<List<ProductTransaction>> GetByProductIdAsync(int productId)
    {
        return await _context.ProductTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }
}
