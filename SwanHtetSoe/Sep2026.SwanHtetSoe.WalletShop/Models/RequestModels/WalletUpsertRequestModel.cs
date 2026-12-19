namespace Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;

public class WalletUpsertRequestModel
{
    public string Name { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public int Gender { get; set; }
    public string Color { get; set; } = null!;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
