using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShop.Domain.Features;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;

namespace Sep2026.GameShop.Api.Controllers;

internal static class GameShopFailures
{
    internal static IActionResult ToActionResult(this GameShopServiceException failure) =>
        failure.Failure switch
        {
            GameShopFailure.NotFound => new NotFoundObjectResult(failure.Message),
            GameShopFailure.Conflict => new ConflictObjectResult(failure.Message),
            _ => new BadRequestObjectResult(failure.Message)
        };

    internal static IActionResult ToActionResult(this PointSystemServiceException failure) =>
        failure.Failure switch
        {
            PointSystemServiceFailure.IsNotEnabled => new ObjectResult(failure.Message) { StatusCode = StatusCodes.Status503ServiceUnavailable },
            PointSystemServiceFailure.ApiError => new ObjectResult(failure.Message) { StatusCode = StatusCodes.Status502BadGateway },
            _ => new BadRequestObjectResult(failure.Message)
        };
}
