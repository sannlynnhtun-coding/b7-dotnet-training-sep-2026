using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

public interface IPointSystemService
{
    Task<AddPointResponse> AddPointAsync(CustomAddPointRequest request);
}
