using Microsoft.AspNetCore.Mvc;
using Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;
using Sep2026.WalletShop.Domain.Features.DailyClaimFeature;
using Sep2026.WalletShop.Domain.Features.PointFeature;
using Sep2026.WalletShop.Domain.Models.PointApi;
using Sep2026.WalletShop.Domain.Models.User;
using Sep2026.WalletShop.Features.UserFeature;

namespace Sep2026.SwanHtetSoe.WalletShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PointController : ControllerBase
{
    private readonly IPointApiService    _pointApiClient;
    private readonly IUserService       _userService;
    private readonly IDailyClaimService _dailyClaimService;

    public PointController(
        IPointApiService    pointApiClient,
        IUserService       userService,
        IDailyClaimService dailyClaimService)
    {
        _pointApiClient    = pointApiClient;
        _userService       = userService;
        _dailyClaimService = dailyClaimService;
    }

    [HttpGet("balance/{userCode}")]
    public async Task<IActionResult> GetPointBalance(string userCode)
    {
        IActionResult response = Ok();

        Result<AccountBalanceResponse> result = await _pointApiClient.GetBalanceAsync(userCode);
        result.Match(
            success:  balance => response = Ok(balance),
            disabled: ()      => response = Ok(PointApiConstants.Messages.PointSystemDisabled),
            failure:  error   => response = BadRequest(error));

        return response;
    }

    [HttpGet("rewards")]
    public async Task<IActionResult> GetActiveRewards()
    {
        IActionResult response = Ok();

        Result<List<RewardDto>> result = await _pointApiClient.GetActiveRewardsAsync();
        result.Match(
            success:  rewards => response = Ok(rewards),
            disabled: ()      => response = Ok(PointApiConstants.Messages.PointSystemDisabled),
            failure:  error   => response = BadRequest(error));

        return response;
    }

    [HttpPost("claim-reward")]
    public async Task<IActionResult> ClaimReward([FromBody] ClaimRewardRequestModel requestModel)
    {
        UserDto? user = await _userService.GetByUserCode(requestModel.UserCode);
        if (user == null)
            return NotFound(PointApiConstants.Messages.UserNotFound);

        ClaimRewardRequest claimRequest = new ClaimRewardRequest
        {
            ExternalUserId = user.UserCode,
            RewardId       = requestModel.RewardId,
            ReferenceId    = Guid.NewGuid().ToString()
        };

        IActionResult response = default!;

        Result result = await _pointApiClient.ClaimRewardAsync(claimRequest);
        result.Match(
            success:  ()    => response = Ok(PointApiConstants.Messages.RewardClaimed),
            disabled: ()    => response = Ok(PointApiConstants.Messages.PointSystemDisabled),
            failure:  error => response = BadRequest(error));

        return response;
    }

    [HttpPost("claim-daily")]
    public async Task<IActionResult> ClaimDailyReward([FromBody] ClaimDailyRewardRequestModel requestModel)
    {
        UserDto? user = await _userService.GetByUserCode(requestModel.UserCode);
        if (user == null)
            return NotFound(PointApiConstants.Messages.UserNotFound);

        IActionResult response = Ok();

        Result result = await _dailyClaimService.ClaimDailyLoginAsync(user);
        result.Match(
            success:  ()    => response = Ok(PointApiConstants.Messages.DailyRewardClaimed),
            disabled: ()    => response = Ok(PointApiConstants.Messages.PointSystemDisabled),
            failure:  error => response = BadRequest(error));

        return response;
    }
}
