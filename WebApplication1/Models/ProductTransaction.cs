using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Api.Models;

public class ProductTransaction
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }

    public TransactionType TransactionType { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [StringLength(250)]
    public string? Remarks { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
}
