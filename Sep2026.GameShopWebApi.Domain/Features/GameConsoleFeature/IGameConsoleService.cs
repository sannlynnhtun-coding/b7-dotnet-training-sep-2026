using Sep2026.GameShopWebApi.Domain.Models;

namespace Sep2026.GameShopWebApi.Domain.Features.GameConsoleFeature
{
    public interface IGameConsoleService
    {
        Task<GameConsoleModel.Response> CreateGameConsoleAsync(GameConsoleModel.CreateRequest createRequest);
        Task<bool> DeleteGameConsoleAsync(int id, bool isHardDelete = false);
        Task<List<GameConsoleModel.Response>> GetallGameConsolesAsync();
        Task<GameConsoleModel.Response> GetGameConsoleByIdAsync(int id);
        Task<GameConsoleModel.Response> UpdateGameConsoleAsync(int id, GameConsoleModel.UpdateRequest updateRequest);

    }
}