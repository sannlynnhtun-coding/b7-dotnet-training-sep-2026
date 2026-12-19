using Sep2026.SwanHtetSoe.WalletShop.Database.Models;
using Sep2026.WalletShop.Domain.Models.Sales;

namespace Sep2026.WalletShop.Features.SaleFeature
{
    public class SalePointDecorator : ISaleService
    {
        private readonly ISaleService    _inner;
        private readonly IPointApiClient _pointApiClient;
        private readonly IUserService    _userService;

        public SalePointDecorator(ISaleService inner, IPointApiClient pointApiClient, IUserService userService)
        {
            _inner          = inner;
            _pointApiClient = pointApiClient;
            _userService    = userService;
        }

        public Task<List<SaleDto>> GetMyPurchases(int userId) => _inner.GetMyPurchases(userId);

        public async Task<SellResult<WalletDto>> SellWalletAsync(SellWalletDto dto)
        {
            SellResult<WalletDto> result = await _inner.SellWalletAsync(dto);
            if (result.IsSuccess && dto.UserId.HasValue)
            {
                var purchases = await _inner.GetMyPurchases(dto.UserId.Value);
                var user      = await _userService.GetById(dto.UserId.Value);

                await AwardPointsForFirstPurchase(user, purchases);
                await AwardPointsForPurchase(user, purchases.LastOrDefault(), totalAmount: result.Value!.CalculateTotalAmount(dto.Qty));
            }
            return result;
        }

        private async Task AwardPointsForFirstPurchase(UserDto? user, List<SaleDto> purchases)
        {
            try
            {
                if (purchases.Count == 1 && user != null)
                {
                    await _pointApiClient.ProcessEventAsync(new ProcessEventRequest
                    {
                        ExternalUserId = user.UserCode,
                        FullName       = user.FullName,
                        Mobile         = user.Mobile,
                        Email          = user.Email,
                        EventKey       = EventKeys.FIRST_PURCHASE
                    });
                }
            }
            catch (Exception ex) { Console.WriteLine($"Point API error (first purchase): {ex.Message}"); }
        }

        private async Task AwardPointsForPurchase(UserDto? user, SaleDto? lastPurchase, decimal totalAmount)
        {
            try
            {
                if (user != null)
                {
                    string referenceId = lastPurchase?.InvoiceNo ?? string.Empty;

                    await _pointApiClient.ProcessEventAsync(new ProcessEventRequest
                    {
                        ExternalUserId = user.UserCode,
                        FullName       = user.FullName,
                        Mobile         = user.Mobile,
                        Email          = user.Email,
                        EventKey       = EventKeys.PURCHASE,
                        CustomerAmount = totalAmount,
                        ReferenceId    = referenceId
                    });
                }
            }
            catch (Exception ex) { Console.WriteLine($"Point API error (purchase): {ex.Message}"); }
        }
    }
}
