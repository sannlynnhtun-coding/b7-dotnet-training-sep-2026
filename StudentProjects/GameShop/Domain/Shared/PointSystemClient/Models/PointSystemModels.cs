namespace Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

public class PointSystemResponse
{
    public bool IsSuccess { get; set; } = false;
    public string Message { get; set; } = "";
    public bool isFailure => !IsSuccess;
}
public class PointSystemErrorResponse
{
    public string Error { get; set; } = "";
}

public class PointSystemSuccessResponse
{
    public string Success { get; set; } = "";
}

public class AddPointRequest
{
    public string? ExternalUserId { get; set; }
    public string? FullName { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? EventKey { get; set; }
    public int? CustomerAmount { get; set; }
    public string? ReferenceId { get; set; }
}

public class CustomAddPointRequest
{
    public int CustomerId { get; set; } = 0;
    public string EventKey { get; set; } = "";
    public decimal CustomerAmount { get; set; } = 0m;
    public string ReferenceId { get; set; } = "";
}

public class ViewBalanceResponse
{
    public string AccountId { get; set; } = "";
    public string ExternalUserId { get; set; } = "";
    public string FullName { get; set; } = "";
    public int CurrentBalance { get; set; } = 0;
    public int LifetimePoints { get; set; } = 0;
}

public class ViewRewardsResponse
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

public class AddPointResponse : PointSystemResponse
{
    public int CurrentBalance { get; set; } = 0;
}
