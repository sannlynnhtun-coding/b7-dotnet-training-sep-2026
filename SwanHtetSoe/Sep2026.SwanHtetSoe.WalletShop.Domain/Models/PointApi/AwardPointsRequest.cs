namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class AwardPointsRequest
{
    public int UserId { get; set; }
    public decimal PurchaseAmount { get; set; }
    public int SaleId { get; set; }
}
