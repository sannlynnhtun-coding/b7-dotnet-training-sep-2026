using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using Sep2026.GameShop.Domain.Utils;

namespace Sep2026.GameShop.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoyaltyPointController : ControllerBase
{
    private readonly IPointSystemService _pointSystemService;

    public LoyaltyPointController(IPointSystemService pointSystemService)
    {
        _pointSystemService = pointSystemService;
    }

    [HttpGet("rewards")]
    public async Task<IActionResult> GetAllRewards()
    {
        try
        {
            var rewards = await _pointSystemService.GetRewardsAsync();
            return Ok(rewards);
        }
        catch (PointSystemServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetCustomerPoints(int customerId)
    {
        try
        {
            var points = await _pointSystemService.GetAccountLookUpAsync(customerId);
            return Ok(points);
        }
        catch(PointSystemServiceException ex)
        {
            return ex.ToActionResult();
        }   
    }

    [HttpPost("events")]
    public async Task<IActionResult> ProcessEvent(PointSystemModel.CustomProcessEventRequest request)
    {
        try
        {
            //var result = await _pointSystemService.PostProcessEventAsync(request);
            var result  = await _pointSystemService.ExecuteProcessEventAsync(request);
            return Ok(result);
        }
        catch (PointSystemServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpPost("claim-reward")]
    public async Task<IActionResult> ClaimReward(PointSystemModel.CustomClaimRewardRequest request)
    {
        try
        {

            var result = await _pointSystemService.ExecuteClaimRewardAsync(request);
            return Ok(result);
        }
        catch (PointSystemServiceException ex)
        {
            return ex.ToActionResult();
        }
    }
}
