
namespace MT.InventoryManagement.NLayer.Domain.Features.PurchaseFeature;

public class PurchaseRequest
{
    public int SupplierId { get; set; }
    public List<PurchaseDetailRequest> Items { get; set; } = new();
}

public class PurchaseDetailRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}

public class PurchaseResponse
{
    public int PurchaseId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = null!;
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public List<PurchaseDetailResponse> Items { get; set; } = new();
}

public class PurchaseDetailResponse
{
    public int PurchaseDetailId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SubTotal { get; set; }
}