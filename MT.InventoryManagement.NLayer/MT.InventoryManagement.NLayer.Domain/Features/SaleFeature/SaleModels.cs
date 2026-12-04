namespace MT.InventoryManagement.NLayer.Domain.Features.SaleFeature;

public class SaleRequest
{
    public List<SaleDetailRequest> Items { get; set; } = new();
}

public class SaleDetailRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class SaleResponse
{
    public int SaleId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public List<SaleDetailResponse> Items { get; set; } = new();
}

public class SaleDetailResponse
{
    public int SaleDetailId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
}