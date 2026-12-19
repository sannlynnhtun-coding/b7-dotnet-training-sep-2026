using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class PointApiClient : IPointApiClient
{
    private readonly HttpClient _client;

    private readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public PointApiClient(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient(PointApiConstants.ClientName);
    }

    public async Task<Result> ProcessEventAsync(ProcessEventRequest request)
    {
        try
        {
            var response = await _client.PostAsJsonAsync(PointApiConstants.Routes.ProcessEvent, request);

            if (IsDisabledResponse(response)) return Result.Disabled();

            return response.IsSuccessStatusCode
                ? Result.Ok()
                : Result.Failure($"HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex) { return Result.Failure(ex.Message); }
    }

    public async Task<Result<AccountBalanceResponse>> GetBalanceAsync(string externalUserId)
    {
        try
        {
            var response = await _client.GetAsync($"{PointApiConstants.Routes.AccountLookup}/{externalUserId}");

            if (IsDisabledResponse(response)) return Result<AccountBalanceResponse>.Disabled();

            if (!response.IsSuccessStatusCode)
                return Result<AccountBalanceResponse>.Failure($"HTTP {(int)response.StatusCode}");

            var data = await JsonSerializer.DeserializeAsync<AccountBalanceResponse>(
                              await response.Content.ReadAsStreamAsync(), _options);
            return data is null
                ? Result<AccountBalanceResponse>.Failure("Empty response")
                : Result<AccountBalanceResponse>.Ok(data);
        }
        catch (Exception ex) { return Result<AccountBalanceResponse>.Failure(ex.Message); }
    }

    public async Task<Result<List<RewardDto>>> GetActiveRewardsAsync()
    {
        try
        {
            var response = await _client.GetAsync(PointApiConstants.Routes.ActiveRewards);

            if (IsDisabledResponse(response)) return Result<List<RewardDto>>.Disabled();

            if (!response.IsSuccessStatusCode)
                return Result<List<RewardDto>>.Failure($"HTTP {(int)response.StatusCode}");

            var data = await JsonSerializer.DeserializeAsync<List<RewardDto>>(
                              await response.Content.ReadAsStreamAsync(), _options);
            return data is null
                ? Result<List<RewardDto>>.Failure("Empty response")
                : Result<List<RewardDto>>.Ok(data);
        }
        catch (Exception ex) { return Result<List<RewardDto>>.Failure(ex.Message); }
    }

    public async Task<Result> ClaimRewardAsync(ClaimRewardRequest request)
    {
        try
        {
            var response = await _client.PostAsJsonAsync(PointApiConstants.Routes.ClaimRedemption, request);

            if (IsDisabledResponse(response)) return Result.Disabled();

            return response.IsSuccessStatusCode
                ? Result.Ok()
                : Result.Failure($"HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex) { return Result.Failure(ex.Message); }
    }

    private static bool IsDisabledResponse(HttpResponseMessage response) =>
        response.StatusCode == HttpStatusCode.ServiceUnavailable &&
        response.ReasonPhrase == PointApiConstants.DisabledReasonPhrase;
}
