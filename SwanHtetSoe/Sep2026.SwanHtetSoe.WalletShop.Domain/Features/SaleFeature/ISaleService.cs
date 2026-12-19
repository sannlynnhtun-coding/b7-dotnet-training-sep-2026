using Sep2026.WalletShop.Domain.Models.Sales;
using Sep2026.WalletShop.Domain.Models.Wallet;

namespace Sep2026.WalletShop.Features.SaleFeature
{
    public interface ISaleService
    {
        Task<SellResult<WalletDto>> SellWalletAsync(SellWalletDto dto);

        Task<List<SaleDto>> GetMyPurchases(int userId);
    }
}
