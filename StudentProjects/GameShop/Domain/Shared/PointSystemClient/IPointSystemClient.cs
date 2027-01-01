using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Shared.PointSystemClient;

public interface IPointSystemClient
{
    Task<TResponse?> ExecuteAsync<TRequest, TResponse>(PointSystemEndpoints pointSystemEndpoints, TRequest? request) where TResponse : class;
}
