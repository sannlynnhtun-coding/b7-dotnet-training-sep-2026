namespace Sep2026.WalletShop.Domain.Helper
{
    public static class CurrencyExtensions
    {
        public static string ToCurrency(this decimal value) => value.ToString("C0");
    }
}
