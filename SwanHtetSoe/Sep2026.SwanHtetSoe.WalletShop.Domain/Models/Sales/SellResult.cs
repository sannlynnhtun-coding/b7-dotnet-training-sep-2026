namespace Sep2026.WalletShop.Domain.Models.Sales;

public sealed class SellResult
{
    public bool   IsSuccess       { get; private set; }
    public bool   WalletNotFound  { get; private set; }
    public bool   InsufficientStock { get; private set; }
    public bool   DeductionFailed { get; private set; }

    private SellResult() { }

    public static SellResult Success()      => new() { IsSuccess         = true };
    public static SellResult NotFound()     => new() { WalletNotFound    = true };
    public static SellResult NoStock()      => new() { InsufficientStock = true };
    public static SellResult DeductFailed() => new() { DeductionFailed   = true };

    public void Match(
        Action         success,
        Action         walletNotFound,
        Action         insufficientStock,
        Action         deductionFailed)
    {
        if (IsSuccess)         { success();          return; }
        if (WalletNotFound)    { walletNotFound();   return; }
        if (InsufficientStock) { insufficientStock(); return; }
        deductionFailed();
    }
}

public sealed class SellResult<T>
{
    public bool IsSuccess { get; private set; }
    public bool WalletNotFound { get; private set; }
    public bool InsufficientStock { get; private set; }
    public bool DeductionFailed { get; private set; }
    public T? Value { get; private set; }
    private SellResult() { }

    public static SellResult<T> Success(T? value) => new() { IsSuccess = true, Value = value };
    public static SellResult<T> NotFound() => new() { WalletNotFound = true };
    public static SellResult<T> NoStock() => new() { InsufficientStock = true };
    public static SellResult<T> DeductFailed() => new() { DeductionFailed = true };
    public void Match(
        Action success,
        Action walletNotFound,
        Action insufficientStock,
        Action deductionFailed)
    {
        if (IsSuccess) { success(); return; }
        if (WalletNotFound) { walletNotFound(); return; }
        if (InsufficientStock) { insufficientStock(); return; }
        deductionFailed();
    }

}

