namespace Sep2026.GameShop.Domain.Shared.PointSystemClient;

public sealed class PointSystemServiceException(string? message, PointSystemServiceFailure failure = PointSystemServiceFailure.IsNotEnabled) : Exception(message)
{
    public PointSystemServiceFailure Failure { get; } = failure;
}

public enum PointSystemServiceFailure
{
    InvalidRequest,
    IsNotEnabled,
    ApiError
}
