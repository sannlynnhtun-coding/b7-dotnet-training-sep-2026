using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Features.GameFeature;

public interface IGameService
{
    Task<List<GameResponse>> GetAllGamesAsync();
    Task<GameResponse> GetGameByIdAsync(int id);
    Task<GameResponse> CreateGameAsync(CreateGameRequest createRequest);
    Task<GameResponse> UpdateGameAsync(int id, UpdateGameRequest updateRequest);
    Task<bool> DeleteGameAsync(int id, bool isHardDelete = false);
}
