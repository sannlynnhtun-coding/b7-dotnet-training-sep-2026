namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public static class PointApiConstants
{
    public const string ClientName            = "PointApi";
    public const string ConfigSection         = "PointApi";
    public const string DisabledReasonPhrase  = "PointApi is disabled in configuration";

    public static class Routes
    {
        public const string ProcessEvent      = "/api/v1/events/process";
        public const string AccountLookup     = "/api/v1/accounts/lookup";
        public const string ActiveRewards     = "/api/v1/rewards/active";
        public const string ClaimRedemption   = "/api/v1/redemption/claim";
    }
}
