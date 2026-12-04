namespace MT.InventoryManagement.NLayer.Domain.Features.StockTransactionFeature;

public class StockTransactionResponse
{
    public int TransactionId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public string TransactionType { get; set; } = null!;
    public int Quantity { get; set; }
    public int? PurchaseId { get; set; }
    public int? SaleId { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}