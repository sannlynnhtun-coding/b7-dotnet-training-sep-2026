namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class ClaimRewardRequest
{
    public string ExternalUserId { get; set; } = string.Empty;
    public string RewardId       { get; set; } = string.Empty;
}
