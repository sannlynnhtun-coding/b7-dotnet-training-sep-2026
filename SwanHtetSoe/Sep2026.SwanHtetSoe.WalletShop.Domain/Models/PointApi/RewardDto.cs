namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class RewardDto
{
    public string  Id            { get; set; } = string.Empty;
    public string  Name          { get; set; } = string.Empty;
    public string  Description   { get; set; } = string.Empty;
    public decimal PointCost     { get; set; }
    public int     StockQuantity { get; set; }
    public bool    IsActive      { get; set; }
}
