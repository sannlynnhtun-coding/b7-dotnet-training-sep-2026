namespace Sep2026.WalletShop.Domain.Features.DailyClaimFeature;

public interface IDailyClaimService
{
    Task<Result> ClaimDailyLoginAsync(UserDto user);
}
