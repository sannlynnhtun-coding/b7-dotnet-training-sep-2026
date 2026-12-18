using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using Sep2026.GameShop.Domain.Utils;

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

    public Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync()
    {
        return _client.GetRewardsAsync();
    }
        

    public Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(int customerId)
    {
        return _client.GetAccountLookUpAsync($"customer-{customerId}");
    }
        

    public Task<bool> ExecuteClaimRewardAsync(PointSystemModel.CustomClaimRewardRequest request)
    {
        var claimRewardRequest = ModelConverter.ToClaimRewardRequest(request);
        return _client.PostClaimRewardAsync(claimRewardRequest);
    }
        

    public async Task<string> ExecuteProcessEventAsync(PointSystemModel.CustomProcessEventRequest request)
    {
        try
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId && !c.IsDeleted);
            if (customer == null)
                throw new PointSystemServiceException("Customer not found", PointSystemServiceFailure.InvalidRequest);

            var processEventRequest = new PointSystemModel.ProcessEventRequest
            {
                CustomerAmount = Convert.ToInt32(request.CustomerAmount),
                ExternalUserId = $"customer-{customer.Id}",
                Email = customer.CustomerEmail ?? "",
                FullName = customer.CustomerName,
                Mobile = customer.CustomerPhoneNumber,
                EventKey = request.EventKey,
                ReferenceId = $"game-session-{Guid.NewGuid()}"
            };

            var result = await _client.PostProcessEventAsync(processEventRequest);
            return $"Points Received.Total point : {result.CurrentBalance} points";
        }
        catch (PointSystemServiceException ex)
        {
            return ex.Message;
        }
    }

  
}
