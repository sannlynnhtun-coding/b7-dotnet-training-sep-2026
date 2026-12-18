using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

public interface IPointSystemService
{
    Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(int customerId);
    Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync();
    Task<bool> ExecuteClaimRewardAsync(PointSystemModel.CustomClaimRewardRequest request);
    Task<string> ExecuteProcessEventAsync(PointSystemModel.CustomProcessEventRequest request);
}
