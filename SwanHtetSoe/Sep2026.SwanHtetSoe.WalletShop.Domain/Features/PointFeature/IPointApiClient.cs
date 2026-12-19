using Sep2026.WalletShop.Domain.Models.PointApi;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public interface IPointApiClient
{
    Task<Result>                         ProcessEventAsync(ProcessEventRequest request);
    Task<Result<AccountBalanceResponse>> GetBalanceAsync(string externalUserId);
    Task<Result<List<RewardDto>>>        GetActiveRewardsAsync();
    Task<Result>                         ClaimRewardAsync(ClaimRewardRequest request);
}
