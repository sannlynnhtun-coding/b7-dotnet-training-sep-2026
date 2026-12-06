using Sep2026.GameShopWebApi.Domain.Models;

namespace Sep2026.GameShopWebApi.Domain.Features.GameSessionFeature
{
    public interface IGameSessionService
    {
        Task<GameSessionModel.Response> CreateGameSessionAsync(GameSessionModel.CreateRequest createRequest);
        Task<bool> DeleteGameSessionAsync(int id, bool isHardDelete = false);
        Task<List<GameSessionModel.Response>> GetAllGameSessionsAsync();
        Task<GameSessionModel.Response> GetGameSessionByIdAsync(int id);
        Task<GameSessionModel.Response> UpdateGameSessionAsync(int id, GameSessionModel.UpdateRequest updateRequest);
    }
}