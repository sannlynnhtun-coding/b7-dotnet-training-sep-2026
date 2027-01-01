using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.GameConsoleFeature;

public interface IGameConsoleService
{
    Task<GameConsoleResponse> CreateGameConsoleAsync(CreateGameConsoleRequest createRequest);
    Task<bool> DeleteGameConsoleAsync(int id, bool isHardDelete = false);
    Task<List<GameConsoleResponse>> GetallGameConsolesAsync();
    Task<GameConsoleResponse> GetGameConsoleByIdAsync(int id);
    Task<GameConsoleResponse> UpdateGameConsoleAsync(int id, UpdateGameConsoleRequest updateRequest);

}
