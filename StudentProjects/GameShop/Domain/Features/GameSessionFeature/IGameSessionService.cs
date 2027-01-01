using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.GameSessionFeature;

public interface IGameSessionService
{
    Task<GameSessionResponse> CreateGameSessionAsync(CreateGameSessionRequest createRequest);
    Task<bool> DeleteGameSessionAsync(int id, bool isHardDelete = false);
    Task<List<GameSessionResponse>> GetAllGameSessionsAsync();
    Task<GameSessionResponse> GetGameSessionByIdAsync(int id);
    Task<GameSessionResponse> UpdateGameSessionAsync(int id, UpdateGameSessionRequest updateRequest);
}
