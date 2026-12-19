namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public sealed class Result
{
    public bool IsSuccess { get; }
    public bool IsDisabled { get; }
    public string? Error { get; }

    private Result(bool isSuccess, bool isDisabled, string? error)
    {
        IsSuccess = isSuccess;
        IsDisabled = isDisabled;
        Error = error;
    }

    public static Result Ok()                  => new(true,  false, null);
    public static Result Disabled()            => new(false, true,  null);
    public static Result Failure(string error) => new(false, false, error);

    public void Match(
        Action         success,
        Action         disabled,
        Action<string> failure)
    {
        if (IsSuccess)  { success();  return; }
        if (IsDisabled) { disabled(); return; }
        failure(Error!);
    }
}

public class Result<T>
{
    public bool   IsSuccess  { get; private set; }
    public bool   IsDisabled { get; private set; }
    public T?     Value      { get; private set; }
    public string Error      { get; private set; } = string.Empty;

    public static Result<T> Ok(T value)           => new() { IsSuccess = true,  Value = value };
    public static Result<T> Disabled()            => new() { IsDisabled = true };
    public static Result<T> Failure(string error) => new() { Error = error };

    public void Match(
        Action<T>      success,
        Action         disabled,
        Action<string> failure)
    {
        if (IsSuccess)  { success(Value!); return; }
        if (IsDisabled) { disabled();      return; }
        failure(Error);
    }
}

