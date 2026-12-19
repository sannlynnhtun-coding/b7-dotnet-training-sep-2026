using System.Net;
using Microsoft.Extensions.Options;
using Sep2026.WalletShop.Domain.Models.PointApi;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class PointApiEnabledHandler : DelegatingHandler
{
    private readonly IOptionsMonitor<PointApiSettings> _settings;

    public PointApiEnabledHandler(IOptionsMonitor<PointApiSettings> settings)
    {
        _settings = settings;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!IsPointApiEnabled())
            return Task.FromResult(BuildDisabledResponse());

        return base.SendAsync(request, cancellationToken);
    }

    private bool IsPointApiEnabled() => _settings.CurrentValue.Enabled;

    private static HttpResponseMessage BuildDisabledResponse() =>
        new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            ReasonPhrase = PointApiConstants.DisabledReasonPhrase
        };
}
