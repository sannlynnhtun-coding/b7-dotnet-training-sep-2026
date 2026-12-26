using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Sep2026.WalletShop.Domain.Models.PointApi;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class PointApiService : IPointApiService
{
    private readonly HttpClient _client;
    private readonly IOptionsMonitor<PointApiSettings> _settings;

    private readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public PointApiService(IHttpClientFactory httpClientFactory, IOptionsMonitor<PointApiSettings> settings)
    {
        _client   = httpClientFactory.CreateClient(PointApiConstants.ClientName);
        _settings = settings;
    }

    #region AwardPointsAsync

    public async Task<Result<AwardPointsResponse>> AwardPointsAsync(AwardPointsRequest request)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, PointApiConstants.Routes.ProcessEvent)
            {
                Content = JsonContent.Create(request)
            };
            var response = await SendRequestAsync(httpRequest);
            return await ParseJsonResultAsync<AwardPointsResponse>(response);
        }
        catch (Exception ex) { return Result<AwardPointsResponse>.Failure(ex.Message); }
    }

    #endregion

    #region GetBalanceAsync

    public async Task<Result<AccountBalanceResponse>> GetBalanceAsync(string externalUserId)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Get,
                $"{PointApiConstants.Routes.AccountLookup}/{externalUserId}");

            var response = await SendRequestAsync(httpRequest);
            return await ParseJsonResultAsync<AccountBalanceResponse>(response);
        }
        catch (Exception ex) { return Result<AccountBalanceResponse>.Failure(ex.Message); }
    }

    #endregion

    #region GetActiveRewardsAsync

    public async Task<Result<List<RewardDto>>> GetActiveRewardsAsync()
    {
        try
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, PointApiConstants.Routes.ActiveRewards);
            var response    = await SendRequestAsync(httpRequest);
            return await ParseJsonResultAsync<List<RewardDto>>(response);
        }
        catch (Exception ex) { return Result<List<RewardDto>>.Failure(ex.Message); }
    }

    #endregion

    #region ClaimRewardAsync

    public async Task<Result> ClaimRewardAsync(ClaimRewardRequest request)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, PointApiConstants.Routes.ClaimRedemption)
            {
                Content = JsonContent.Create(request)
            };
            var response = await SendRequestAsync(httpRequest);
            return await ParseResultAsync(response);
        }
        catch (Exception ex) { return Result.Failure(ex.Message); }
    }

    #endregion

    #region SendRequestAsync

    private async Task<HttpResponseMessage> SendRequestAsync(HttpRequestMessage request)
    {
        if (!_settings.CurrentValue.Enabled)
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                ReasonPhrase = PointApiConstants.DisabledReasonPhrase
            };

        return await _client.SendAsync(request);
    }

    #endregion

    #region ParseResultAsync

    private static async Task<Result> ParseResultAsync(HttpResponseMessage response)
    {
        if (IsDisabledResponse(response)) return Result.Disabled();

        return response.IsSuccessStatusCode
            ? Result.Ok()
            : Result.Failure(await GetErrorMessageAsync(response));
    }

    #endregion

    #region ParseJsonResultAsync

    private async Task<Result<T>> ParseJsonResultAsync<T>(HttpResponseMessage response)
    {
        if (IsDisabledResponse(response)) return Result<T>.Disabled();

        if (!response.IsSuccessStatusCode)
            return Result<T>.Failure(await GetErrorMessageAsync(response));

        var data = await JsonSerializer.DeserializeAsync<T>(
                       await response.Content.ReadAsStreamAsync(), _options);
        return data is null
            ? Result<T>.Failure(PointApiConstants.Messages.EmptyResponse)
            : Result<T>.Ok(data);
    }

    #endregion

    #region IsDisabledResponse

    private static bool IsDisabledResponse(HttpResponseMessage response) =>
        response.StatusCode == HttpStatusCode.ServiceUnavailable &&
        response.ReasonPhrase == PointApiConstants.DisabledReasonPhrase;

    #endregion

    #region GetErrorMessageAsync

    private static async Task<string> GetErrorMessageAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(body)
            ? $"HTTP {(int)response.StatusCode}"
            : $"{body}";
    }

    #endregion
}
