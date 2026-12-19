using Microsoft.EntityFrameworkCore;

namespace Sep2026.WalletShop.Features.SaleFeature
{
    public class SaleService : ISaleService
    {
        private readonly WalletShopDbContext _db;
        private readonly IWalletService      _walletService;

        public SaleService(WalletShopDbContext db, IWalletService walletService)
        {
            _db            = db;
            _walletService = walletService;
        }

        #region SellWalletAsync
        public async Task<SellResult<WalletDto>> SellWalletAsync(SellWalletDto dto)
        {
            WalletDto? wallet = await _walletService.FindWallet(dto.NameOrCode);
            if (wallet == null)
                return SellResult<WalletDto>.NotFound();

            if (!wallet.HasSufficientStock(dto.Qty))
                return SellResult<WalletDto>.NoStock();

            bool deducted = await _walletService.DeductStock(wallet, dto.Qty);
            if (!deducted)
                return SellResult<WalletDto>.DeductFailed();

            decimal totalAmount = wallet.CalculateTotalAmount(dto.Qty);

            Sale sale = new Sale
            {
                WalletId    = wallet.Id,
                UserId      = dto.UserId,
                ProductCode = wallet.ProductCode,
                WalletName  = wallet.Name,
                SoldQty     = dto.Qty,
                TotalAmount = totalAmount,
                SaleDate    = DateTime.Now
            };

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();

            return SellResult<WalletDto>.Success(wallet);
        }
        #endregion

        #region GetMyPurchases
        public async Task<List<SaleDto>> GetMyPurchases(int userId)
        {
            return await _db.Sales
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.SaleId)
                .Select(s => new SaleDto
                {
                    SaleId      = s.SaleId,
                    WalletId    = s.WalletId,
                    UserId      = s.UserId,
                    ProductCode = s.ProductCode,
                    WalletName  = s.WalletName,
                    SoldQty     = s.SoldQty,
                    TotalAmount = s.TotalAmount,
                    SaleDate    = s.SaleDate
                })
                .ToListAsync();
        }
        #endregion
    }
}
