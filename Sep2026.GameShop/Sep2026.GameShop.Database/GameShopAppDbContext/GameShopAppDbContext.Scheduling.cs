using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Sep2026.GameShop.Database.GameShopAppDbContext;

public partial class GameShopAppDbContext
{
    #region Serialize scheduling and stock changes

    public async Task<IDbContextTransaction> BeginSchedulingTransactionAsync()
    {
        var transaction = await Database.BeginTransactionAsync();
        
        try
        {
            await Database.ExecuteSqlRawAsync("""
                DECLARE @result int;
                EXEC @result = sp_getapplock @Resource = 'GameShopScheduling', @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 15000;
                IF @result < 0 THROW 50001, 'Unable to lock game shop scheduling.', 1;
                """);

            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }

    #endregion
}
