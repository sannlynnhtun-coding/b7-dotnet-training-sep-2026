namespace Sep2026.WalletShop.Domain.Models.Sales
{
    public class SaleItemDto
    {
        public WalletDto Wallet { get; set; } = null!;
        public int Qty { get; set; }
    }
}
