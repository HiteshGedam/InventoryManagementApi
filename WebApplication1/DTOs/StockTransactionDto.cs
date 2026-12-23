using System.ComponentModel.DataAnnotations;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.DTOs;

public class StockTransactionDto
{
    [Required]
    public TransactionType TransactionType { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [StringLength(250)]
    public string? Remarks { get; set; }
}
