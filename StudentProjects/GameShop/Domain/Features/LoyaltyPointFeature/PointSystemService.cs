using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

public class PointSystemService : IPointSystemService
{
    private readonly IPointSystemClient _client;
    private readonly GameShopAppDbContext _db;

    public PointSystemService(IPointSystemClient client, GameShopAppDbContext db)
    {
        _client = client;
        _db = db;
    }

    public async Task<AddPointResponse> AddPointAsync(CustomAddPointRequest request)
    {
        try
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId && !c.IsDeleted);
            if (customer == null)
                throw new PointSystemServiceException("Customer not found", PointSystemServiceFailure.InvalidRequest);

            if (request.CustomerAmount < 0 || request.CustomerAmount > int.MaxValue)
                throw new PointSystemServiceException("Loyalty points could not be awarded: amount exceeds the point service limit.", PointSystemServiceFailure.InvalidRequest);

            var processEventRequest = new AddPointRequest
            {
                CustomerAmount = Convert.ToInt32(request.CustomerAmount),
                ExternalUserId = $"customer-{customer.Id}",
                Email = customer.CustomerEmail ?? "",
                FullName = customer.CustomerName,
                Mobile = customer.CustomerPhoneNumber,
                EventKey = request.EventKey,
                ReferenceId = request.ReferenceId
            };

            var result = await _client.ExecuteAsync<AddPointRequest, AddPointResponse>(PointSystemEndpoints.AddPoint, processEventRequest);
           if (result == null || result.isFailure)
                throw new PointSystemServiceException($"Loyalty points could not be awarded: {result?.Message ?? "Unknown error"}", PointSystemServiceFailure.ApiError);

            return result;
        }
        catch (Exception ex)
        {
            AddPointResponse errorResponse = new AddPointResponse
            {
                IsSuccess = false,
                Message = ex.Message
            };
            return errorResponse;
        }
    }


}
