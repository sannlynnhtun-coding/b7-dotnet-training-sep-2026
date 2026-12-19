namespace Sep2026.WalletShop.Domain.Models.Sales
{
    public class SellWalletDto
    {
        public string NameOrCode { get; set; } = null!;
        public int    Qty        { get; set; }
        public int?   UserId     { get; set; }
    }
}
