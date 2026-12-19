namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class AccountBalanceResponse
{
    public string  AccountId      { get; set; } = string.Empty;
    public string  ExternalUserId { get; set; } = string.Empty;
    public string  FullName       { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public decimal LifetimePoints { get; set; }
}
