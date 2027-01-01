using System.Net.Mime;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Extensions.Configuration;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using Sep2026.GameShop.Domain.Shared.Utils;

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
    //AddPoint
    private async Task<AddPointResponse> AddPoint(AddPointRequest request)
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

        string requestJson = ModelConverter.ToJsonString(request);
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
        {
            RequestUri = new Uri("events/process", UriKind.Relative),
            Method = HttpMethod.Post,
            Content = new StringContent(requestJson, System.Text.Encoding.UTF8, MediaTypeNames.Application.Json)
        };


        HttpResponseMessage response = await SendAsync(httpRequestMessage);
        string responseJson = await response.Content.ReadAsStringAsync();
        var result = ModelConverter.ToObjectResponse<AddPointResponse>(responseJson);
        result.IsSuccess = true;
        return result;
    }
    //ViewBalance
    private async Task<ViewBalanceResponse> ViewBalance(string externalUserId)
    {
        if (string.IsNullOrWhiteSpace(externalUserId))
            throw new PointSystemServiceException("External user Id is required", PointSystemServiceFailure.InvalidRequest);

        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"accounts/lookup/{externalUserId.Trim()}", UriKind.Relative)
        };

        //string responseJson = await ExecuteAsync(request);
        HttpResponseMessage response = await SendAsync(request);
        string responseJson = await response.Content.ReadAsStringAsync();
        return ModelConverter.ToObjectResponse<ViewBalanceResponse>(responseJson);
    }
    //ViewRewards
    private async Task<List<ViewRewardsResponse>> ViewRewards()
    {
        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri("rewards/active", UriKind.Relative)
        };

        HttpResponseMessage response = await SendAsync(request);
        string responseJson = await response.Content.ReadAsStringAsync();
        var result = ModelConverter.ToObjectResponse<List<ViewRewardsResponse>>(responseJson);
        return result;
    }
    //ClaimRewards
    private async Task<PointSystemResponse> ClaimRewards(ClaimRewardRequest request)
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

        await SendAsync(httpRequestMessage);
        var response = new PointSystemResponse
        {   
            IsSuccess = true,
            Message = "Reward claimed successfully"
        };
        return response;
    }

    //Http trigger function to send request to the loyalty point system api and return the response
    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage httpRequestMessage)
    {
        try
        {
            HttpClient httpClient = _httpClientFactory.CreateClient("LoyaltyPointSystemClient");
            HttpResponseMessage response = await httpClient.SendAsync(httpRequestMessage);

            if (!response.IsSuccessStatusCode)
            {
                string errorJson = await response.Content.ReadAsStringAsync();
                var errorObject = ModelConverter.ToObjectResponse<PointSystemErrorResponse>(errorJson);
                string errorMessage = string.IsNullOrWhiteSpace(errorObject?.Error)
                    ? $"Fail to process.There was an error with status code {response.StatusCode}"
                    : errorObject.Error;
                throw new PointSystemServiceException(errorMessage, PointSystemServiceFailure.ApiError);
            }

            return response;
        }
        catch (Exception ex)
        {
            if (ex is PointSystemServiceException)
                throw;
            throw new PointSystemServiceException("Loyalty Point system failure.", PointSystemServiceFailure.ApiError);
        }

    }
    //Generic method to execute the request to the loyalty point system api based on the endpoint and request type
    public async Task<TResponse?> ExecuteAsync<TRequest, TResponse>(PointSystemEndpoints pointSystemEndpoints, TRequest? request) where TResponse : class
    {
        bool isEnabled = Convert.ToBoolean(_configuration["LoyaltyPointSystem:IsEnabled"]);

        if (isEnabled == false)
            throw new PointSystemServiceException("Loyalty point system api is disabled in appsettings.json. Make it 'IsEnabled : true'", PointSystemServiceFailure.IsNotEnabled);

        TResponse? result = null;
        switch (pointSystemEndpoints)
        {
            case PointSystemEndpoints.AddPoint:
                result = await AddPoint((request as AddPointRequest)!) as TResponse;
                break;
            case PointSystemEndpoints.ViewBalance:
                result = await ViewBalance((request as string)!) as TResponse;
                break;
            case PointSystemEndpoints.ViewRewards:
                result = await ViewRewards() as TResponse;
                break;
            case PointSystemEndpoints.ClaimRewards:
                result = await ClaimRewards((request as ClaimRewardRequest)!) as TResponse;
                break;
            default:
                throw new PointSystemServiceException("Invalid endpoint or method",PointSystemServiceFailure.InvalidRequest);
        }
        return result;

    }
    

}
