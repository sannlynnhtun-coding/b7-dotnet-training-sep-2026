using Microsoft.EntityFrameworkCore;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;

namespace Sep2026.SwanHtetSoe.WalletShop.Domain.Features.SaleFeature.SaleReport
{
    public class SaleReportService : ISaleReportService
    {
        private readonly WalletShopDbContext _db;

        public SaleReportService(WalletShopDbContext db)
        {
            _db = db;
        }

        #region GetSalesReport
        public async Task<List<SaleDto>> GetSalesReport()
        {
            return await _db.Sales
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
