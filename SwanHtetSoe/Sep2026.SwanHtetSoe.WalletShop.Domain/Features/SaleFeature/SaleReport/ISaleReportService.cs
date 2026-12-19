namespace Sep2026.SwanHtetSoe.WalletShop.Domain.Features.SaleFeature.SaleReport
{
    public interface ISaleReportService
    {
        Task<List<SaleDto>> GetSalesReport();
    }
}
