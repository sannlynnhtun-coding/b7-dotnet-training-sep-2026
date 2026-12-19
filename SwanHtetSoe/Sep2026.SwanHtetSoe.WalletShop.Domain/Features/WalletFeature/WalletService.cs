
using Microsoft.EntityFrameworkCore;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;

namespace Sep2026.WalletShop.Features.WalletFeature
{
    public class WalletService : IWalletService
    {
        private readonly WalletShopDbContext _db;

        public WalletService(WalletShopDbContext db)
        {
            _db = db;
        }

        #region GetAllWallets
        public async Task<List<WalletDto>> GetAllWallets()
        {
            return await _db.Wallets
                .Where(w => !w.IsDeleted)
                .Select(w => ToDto(w))
                .ToListAsync();
        }
        #endregion

        #region AddWallet
        public async Task AddWallet(WalletCreateDto wallet)
        {
            int maxId = await _db.Wallets.AnyAsync()
                ? await _db.Wallets.MaxAsync(w => w.Id)
                : 0;
            string productCode = $"WAL-{maxId + 1:D4}";

            Wallet entity = new Wallet
            {
                ProductCode   = productCode,
                Name          = wallet.Name,
                Brand         = wallet.Brand,
                Gender        = (byte)wallet.Gender,
                Color         = wallet.Color,
                Price         = wallet.Price,
                StockQuantity = wallet.StockQuantity,
                IsDeleted     = false
            };

            _db.Wallets.Add(entity);
            await _db.SaveChangesAsync();
        }
        #endregion

        #region FindWallet
        public async Task<WalletDto?> FindWallet(string nameOrCode)
        {
            Wallet? wallet = await _db.Wallets
                .Where(w => !w.IsDeleted)
                .Where(w => w.ProductCode.Contains(nameOrCode) || w.Name.Contains(nameOrCode))
                .FirstOrDefaultAsync();

            return wallet == null ? null : ToDto(wallet);
        }
        #endregion

        #region EditWallet
        public async Task EditWallet(WalletEditDto wallet)
        {
            Wallet? entity = await _db.Wallets
                .FirstOrDefaultAsync(w => w.Id == wallet.Id && !w.IsDeleted);

            if (entity == null)
                throw new InvalidOperationException("Wallet not found.");

            entity.Name          = wallet.Name;
            entity.Brand         = wallet.Brand;
            entity.Gender        = (byte)wallet.Gender;
            entity.Color         = wallet.Color;
            entity.Price         = wallet.Price;
            entity.StockQuantity = wallet.StockQuantity;

            await _db.SaveChangesAsync();
        }
        #endregion

        #region DeleteWallet
        public async Task DeleteWallet(int id)
        {
            Wallet? entity = await _db.Wallets.FirstOrDefaultAsync(w => w.Id == id);

            if (entity == null)
                throw new InvalidOperationException("Wallet not found.");

            entity.IsDeleted = true;
            await _db.SaveChangesAsync();
        }
        #endregion

        #region DeductStock
        public async Task<bool> DeductStock(WalletDto wallet, int qty)
        {
            if (!wallet.HasSufficientStock(qty))
                return false;

            Wallet? entity = await _db.Wallets.FirstOrDefaultAsync(w => w.Id == wallet.Id);

            if (entity == null)
                return false;

            entity.StockQuantity -= qty;
            await _db.SaveChangesAsync();

            wallet.StockQuantity -= qty;
            return true;
        }
        #endregion

        private static WalletDto ToDto(Wallet w) => new WalletDto
        {
            Id            = w.Id,
            ProductCode   = w.ProductCode,
            Name          = w.Name,
            Brand         = w.Brand,
            Gender        = (GenderType)w.Gender,
            Color         = w.Color,
            Price         = w.Price,
            StockQuantity = w.StockQuantity,
            IsDeleted     = w.IsDeleted
        };
    }
}
