namespace Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;

public class SellWalletRequestModel
{
    public string NameOrCode { get; set; } = null!;
    public int Qty { get; set; }
    public int? UserId { get; set; }
}
