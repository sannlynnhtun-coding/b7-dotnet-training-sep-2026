using System.Net.Mime;
using Microsoft.Extensions.Configuration;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using Sep2026.GameShop.Domain.Utils;

namespace Sep2026.GameShop.Domain.Shared.PointSystemClient;

public class PointSystemClient : IPointSystemClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public PointSystemClient(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<PointSystemModel.ProcessEventResponse> PostProcessEventAsync(PointSystemModel.ProcessEventRequest request)
    {
        if (request == null)
            throw new PointSystemServiceException("Request body should not be empty", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
            throw new PointSystemServiceException("External user Id is required", PointSystemServiceFailure.InvalidRequest);
        
        if (string.IsNullOrWhiteSpace(request.EventKey))
            throw new PointSystemServiceException("Event Key is required", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.ReferenceId))
            throw new PointSystemServiceException("Reference Key is required", PointSystemServiceFailure.InvalidRequest);
        if (request.CustomerAmount < 0)
            throw new PointSystemServiceException("Customer amount should not be lower than 0", PointSystemServiceFailure.InvalidRequest);

        request.EventKey = request.EventKey.Trim().ToUpper();

        string json = ModelConverter.ToJsonString(request);
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
        {
            RequestUri = new Uri("events/process", UriKind.Relative),
            Method = HttpMethod.Post,
            Content = new StringContent(json, System.Text.Encoding.UTF8, MediaTypeNames.Application.Json)
        };

        string responseJson = await ExecuteAsync(httpRequestMessage);
        return ModelConverter.ToObjectResponse<PointSystemModel.ProcessEventResponse>(responseJson);
    }

    public async Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(string externalUserId)
    {
        if (string.IsNullOrWhiteSpace(externalUserId))
            throw new PointSystemServiceException("External user Id is required", PointSystemServiceFailure.InvalidRequest);

        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"accounts/lookup/{externalUserId}", UriKind.Relative)
        };

        string responseJson = await ExecuteAsync(request);
        return ModelConverter.ToObjectResponse<PointSystemModel.AccountLookUpResponse>(responseJson);
    }

    public async Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync()
    {
        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri("rewards/active", UriKind.Relative)
        };

        string responseJson = await ExecuteAsync(request);
        return ModelConverter.ToObjectResponse<List<PointSystemModel.RewardResponse>>(responseJson);
    }

    public async Task<bool> PostClaimRewardAsync(PointSystemModel.ClaimRewardRequest request)
    {
        if (request == null)
            throw new PointSystemServiceException("Request body must be defined", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
            throw new PointSystemServiceException("External userId is required", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.RewardId))
            throw new PointSystemServiceException("Reward Id is required", PointSystemServiceFailure.InvalidRequest);

        string json = ModelConverter.ToJsonString(request);
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            Content = new StringContent(json, System.Text.Encoding.UTF8, MediaTypeNames.Application.Json),
            RequestUri = new Uri("redemption/claim", UriKind.Relative)
        };

        await ExecuteAsync(httpRequestMessage);
        return true;
    }

    private async Task<string> ExecuteAsync(HttpRequestMessage request)
    {
        bool isEnabled = Convert.ToBoolean(_configuration["LoyaltyPointSystem:IsEnabled"]!);
        if (!isEnabled)
            throw new PointSystemServiceException("Loyalty point system api is disabled in appsettings.json.Make it 'IsEnable : true'", PointSystemServiceFailure.IsNotEnabled);

        HttpClient httpClient = _httpClientFactory.CreateClient("LoyaltyPointSystemClient");

        try
        {
            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string errorJson = await response.Content.ReadAsStringAsync();
                var errorObject = ModelConverter.ToObjectResponse<PointSystemModel.ErrorResponse>(errorJson);
                string errorMessage = string.IsNullOrWhiteSpace(errorObject?.Error)
                    ? $"Fail to process.There was an error with status code {response.StatusCode}"
                    : errorObject.Error;

                throw new PointSystemServiceException(errorMessage, PointSystemServiceFailure.InvalidRequest);
            }

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            if (ex is PointSystemServiceException)
                throw;

            throw new PointSystemServiceException("Loyalty Point system failure.", PointSystemServiceFailure.ApiError);
        }
    }
}
