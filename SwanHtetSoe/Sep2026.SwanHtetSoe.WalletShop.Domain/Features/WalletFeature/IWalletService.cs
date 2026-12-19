
namespace Sep2026.WalletShop.Features.WalletFeature
{
    public interface IWalletService
    {
        Task<List<WalletDto>> GetAllWallets();
        Task AddWallet(WalletCreateDto wallet);
        Task<WalletDto?> FindWallet(string nameOrCode);
        Task EditWallet(WalletEditDto wallet);
        Task DeleteWallet(int id);
        Task<bool> DeductStock(WalletDto wallet, int qty);
    }
}
