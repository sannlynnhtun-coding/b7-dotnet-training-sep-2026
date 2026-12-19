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
    private readonly IPointApiClient    _pointApiClient;
    private readonly IUserService       _userService;
    private readonly IDailyClaimService _dailyClaimService;

    public PointController(
        IPointApiClient    pointApiClient,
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
            disabled: ()      => response = Ok("Point system disabled."),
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
            disabled: ()      => response = Ok("Point system disabled."),
            failure:  error   => response = BadRequest(error));

        return response;
    }

    [HttpPost("claim-reward")]
    public async Task<IActionResult> ClaimReward([FromBody] ClaimRewardRequestModel requestModel)
    {
        UserDto? user = await _userService.GetByUserCode(requestModel.UserCode);
        if (user == null)
            return NotFound("User not found.");

        ClaimRewardRequest claimRequest = new ClaimRewardRequest
        {
            ExternalUserId = user.UserCode,
            RewardId       = requestModel.RewardId
        };

        IActionResult response = default!;

        Result result = await _pointApiClient.ClaimRewardAsync(claimRequest);
        result.Match(
            success:  ()    => response = Ok("Reward Claimed."),
            disabled: ()    => response = Ok("Point system disabled."),
            failure:  error => response = BadRequest(error));

        return response;
    }

    [HttpPost("claim-daily")]
    public async Task<IActionResult> ClaimDailyReward([FromBody] ClaimDailyRewardRequestModel requestModel)
    {
        UserDto? user = await _userService.GetByUserCode(requestModel.UserCode);
        if (user == null)
            return NotFound("User not found.");

        IActionResult response = Ok();

        Result result = await _dailyClaimService.ClaimDailyLoginAsync(user);
        result.Match(
            success:  ()    => response = Ok("Daily reward claimed."),
            disabled: ()    => response = Ok("Point system disabled."),
            failure:  error => response = BadRequest(error));

        return response;
    }
}
