using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Features.GameFeature
{
    public interface IGameService
    {
        Task<List<GamesModel.Response>> GetAllGamesAsync();
        Task<GamesModel.Response> GetGameByIdAsync(int id);
        Task<GamesModel.Response> CreateGameAsync(GamesModel.CreateRequest createRequest);
        Task<GamesModel.Response> UpdateGameAsync(int id, GamesModel.UpdateRequest updateRequest);
        Task<bool> DeleteGameAsync(int id, bool isHardDelete = false);
    }
}
