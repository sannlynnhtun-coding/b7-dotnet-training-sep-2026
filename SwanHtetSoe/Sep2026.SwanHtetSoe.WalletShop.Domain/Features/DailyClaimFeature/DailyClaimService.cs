using Microsoft.EntityFrameworkCore;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;
using Sep2026.WalletShop.Domain.Models.PointApi;

namespace Sep2026.WalletShop.Domain.Features.DailyClaimFeature;

public class DailyClaimService : IDailyClaimService
{
    private readonly WalletShopDbContext _db;
    private readonly IPointApiClient     _pointApiClient;

    public DailyClaimService(WalletShopDbContext db, IPointApiClient pointApiClient)
    {
        _db             = db;
        _pointApiClient = pointApiClient;
    }

    #region ClaimDailyLoginAsync
    public async Task<Result> ClaimDailyLoginAsync(UserDto user)
    {
        DateTime today = DateTime.Today;

        bool alreadyClaimed = await _db.DailyLoginClaims
            .AnyAsync(x => x.UserCode == user.UserCode && x.ClaimDate == today);

        if (alreadyClaimed)
            return Result.Failure("ALREADY_CLAIMED");

        var request = new ProcessEventRequest
        {
            ExternalUserId = user.UserCode,
            FullName       = user.FullName,
            Mobile         = user.Mobile,
            Email          = user.Email,
            EventKey       = EventKeys.DAILY_LOGIN
        };

        Result result = await _pointApiClient.ProcessEventAsync(request);

        if (result.IsSuccess)
        {
            _db.DailyLoginClaims.Add(new DailyLoginClaim { UserCode = user.UserCode, ClaimDate = today });
            await _db.SaveChangesAsync();
        }

        return result;
    }
    #endregion
}
