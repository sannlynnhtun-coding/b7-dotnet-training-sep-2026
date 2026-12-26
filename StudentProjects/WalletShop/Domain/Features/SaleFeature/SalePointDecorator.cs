namespace Sep2026.WalletShop.Features.SaleFeature
{
    public class SalePointDecorator : ISaleService
    {
        private readonly ISaleService    _inner;
        private readonly IPointApiService _pointApiClient;
        private readonly IUserService    _userService;

        public SalePointDecorator(ISaleService inner, IPointApiService pointApiClient, IUserService userService)
        {
            _inner          = inner;
            _pointApiClient = pointApiClient;
            _userService    = userService;
        }

        #region GetMyPurchases

        public Task<List<SaleDto>> GetMyPurchases(int userId) => _inner.GetMyPurchases(userId);

        #endregion

        #region SellWalletAsync

        public async Task<SellResult<WalletDto>> SellWalletAsync(SellWalletDto dto)
        {
            SellResult<WalletDto> result = await _inner.SellWalletAsync(dto);
            if (result.IsSuccess && dto.UserId.HasValue)
            {
                // --- Resolve user & purchase history ---
                var user         = await _userService.GetById(dto.UserId.Value);
                var purchases    = await _inner.GetMyPurchases(dto.UserId.Value);
                var lastPurchase = purchases.LastOrDefault();
                var totalAmount  = result.Value!.CalculateTotalAmount(dto.Qty);

                // Award points for first-time purchase and regular purchase (null = no warning)
                var firstPurchaseApiWarning = await AwardPointsForFirstPurchase(user, purchases, lastPurchase, totalAmount);
                var purchaseApiWarning      = await AwardPointsForPurchase(user, lastPurchase, totalAmount);

                // Collect any API warnings returned from the loyalty point awards
                if (firstPurchaseApiWarning != null) result.ApiWarnings.Add(firstPurchaseApiWarning);
                if (purchaseApiWarning      != null) result.ApiWarnings.Add(purchaseApiWarning);
            }
            return result;
        }

        #endregion

        #region AwardPointsForFirstPurchase

        private async Task<string?> AwardPointsForFirstPurchase(UserDto? user, List<SaleDto> purchases, SaleDto? lastPurchase, decimal totalAmount)
        {
            if (purchases.Count == 1 && user != null)
                return await ProcessPointEventAsync(new PointEventParamDto
                {
                    User        = user,
                    EventKey    = EventKeys.FIRST_PURCHASE,
                    TotalAmount = totalAmount,
                    ReferenceId = lastPurchase?.InvoiceNo ?? string.Empty,
                    Context     = "first purchase"
                });
            return null;
        }

        #endregion

        #region AwardPointsForPurchase

        private async Task<string?> AwardPointsForPurchase(UserDto? user, SaleDto? lastPurchase, decimal totalAmount)
        {
            if (user != null)
                return await ProcessPointEventAsync(new PointEventParamDto
                {
                    User        = user,
                    EventKey    = EventKeys.PURCHASE,
                    TotalAmount = totalAmount,
                    ReferenceId = lastPurchase?.InvoiceNo ?? string.Empty,
                    Context     = "purchase"
                });
            return null;
        }

        #endregion

        #region ProcessPointEventAsync

        private async Task<string?> ProcessPointEventAsync(PointEventParamDto param)
        {
            string? apiWarning = null;

            Result result = await _pointApiClient.AwardPointsAsync(new AwardPointsRequest
            {
                ExternalUserId = param.User.UserCode,
                FullName       = param.User.FullName,
                Mobile         = param.User.Mobile,
                Email          = param.User.Email,
                EventKey       = param.EventKey,
                CustomerAmount = param.TotalAmount,
                ReferenceId    = param.ReferenceId
            });

            result.Match(
                success:  ()      => { },
                disabled: ()      => apiWarning = $"Points service is disabled ({param.Context}).",
                failure:  (error) => apiWarning = $"Points could not be awarded for {param.Context}: {error}");

            if (apiWarning != null)
                Console.WriteLine($"Point API warning: {apiWarning}");

            return apiWarning;
        }

        #endregion
    }
}
