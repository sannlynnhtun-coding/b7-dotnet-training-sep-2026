namespace Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

public class PointSystemModel
{
    public class ProcessEventRequest
    {
        public string? ExternalUserId { get; set; }
        public string? FullName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? EventKey { get; set; }
        public int? CustomerAmount { get; set; }
        public string? ReferenceId { get; set; }
    }

    public class CustomProcessEventRequest
    {
        public int CustomerId { get; set; } = 0;
        public string EventKey { get; set; } = "";
        public decimal CustomerAmount { get; set; } = 0m;
    }

    public class AccountLookUpResponse
    {
        public string AccountId { get; set; } = "";
        public string ExternalUserId { get; set; } = "";
        public string FullName { get; set; } = "";
        public int CurrentBalance { get; set; } = 0;
        public int LifetimePoints { get; set; } = 0;
    }

    public class RewardResponse
    {
        public string Id { get; set; } = "";
        public string SystemId { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int PointCost { get; set; } = 0;
        public int StockQuantity { get; set; } = 0;
        public bool IsActive { get; set; } = false;
    }

    public class ClaimRewardRequest
    {
        public string ExternalUserId { get; set; } = "";
        public string RewardId { get; set; } = "";
        public string ReferenceId { get; set; } = "";
    }

    public class CustomClaimRewardRequest
    {
        public int CustomerId { get; set; } = 0;
        public string RewardId { get; set; } = "";
    }

    public class ProcessEventResponse
    {
        public int CurrentBalance { get; set; } = 0;
    }

    public class ErrorResponse
    {
        public string Error { get; set; } = "";
    }

    public class SuccessResponse
    {
        public string Success { get; set; } = "";
    }
}
