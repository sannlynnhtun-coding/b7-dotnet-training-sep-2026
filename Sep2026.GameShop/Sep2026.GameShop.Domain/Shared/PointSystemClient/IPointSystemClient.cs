using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Shared.PointSystemClient;

public interface IPointSystemClient
{
    Task<PointSystemModel.ProcessEventResponse> PostProcessEventAsync(PointSystemModel.ProcessEventRequest request);
    Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(string externalUserId);
    Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync();
    Task<bool> PostClaimRewardAsync(PointSystemModel.ClaimRewardRequest request);
}
