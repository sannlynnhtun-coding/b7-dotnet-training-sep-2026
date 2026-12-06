namespace Sep2026.GameShopWebApi.Domain;

public enum GameShopFailure
{
    InvalidRequest,
    NotFound,
    Conflict
}

public sealed class GameShopServiceException(string message, GameShopFailure failure = GameShopFailure.InvalidRequest)
    : Exception(message)
{
    public GameShopFailure Failure { get; } = failure;
}
