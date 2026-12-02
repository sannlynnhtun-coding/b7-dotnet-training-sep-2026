using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShopWebApi.Domain.Features.GameFeature;

public class GameService : IGameService
{
    private readonly GameShopAppDbContext _db;

    public GameService(GameShopAppDbContext gameShopAppDbContext)
    {
        _db = gameShopAppDbContext;
    }

    public async Task<List<GamesModel.Response>> GetAllGamesAsync()
    {
        List<Game> games = await _db.Games.ToListAsync();
        List<GamesModel.Response> responses = games.Select(ModelConverter.ConvertGameResponse).ToList();
        return responses;
    }

    public async Task<GamesModel.Response> GetGameByIdAsync(int id)
    {
        Game? game = await _db.Games.FirstOrDefaultAsync(g => g.Id == id);

        if (game == null)
            throw new GameServiceFailureException($"Game with ID {id} is not found");
        var response = ModelConverter.ConvertGameResponse(game);

        return response;
    }

    public async Task<GamesModel.Response> CreateGameAsync(GamesModel.CreateRequest createRequest) {
        //using var transaction = _db.BeginSchedulingTransaction();
        if (createRequest == null)
            throw new GameServiceFailureException("Must define a game to create");

        if (string.IsNullOrWhiteSpace(createRequest.Title))
            throw new GameServiceFailureException("Game title must be defined");

        if (createRequest.TotalStock < 1)
            throw new GameServiceFailureException("Total stock must be at least 1");

        // validate category if provided
        if (createRequest.CategoryId.HasValue)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == createRequest.CategoryId.Value && !c.IsDeleted);
            if (validCategory == null)
                throw new GameServiceFailureException($"Invalid Category Id {createRequest.CategoryId}");
        }

        var newGame = new Game
        {
            Title = createRequest.Title.Trim(),
            CategoryId = createRequest.CategoryId,
            TotalStock = createRequest.TotalStock,
            AvailableStock = createRequest.TotalStock,
            IsDeleted = false
        };

        _db.Games.Add(newGame);
        int status = await _db.SaveChangesAsync();
        
        if (status <= 0)
            throw new GameServiceFailureException("Failed to create new game");

        //transaction.Commit();
        return ModelConverter.ConvertGameResponse(newGame);

        
    }

    public async Task<GamesModel.Response> UpdateGameAsync(int id, GamesModel.UpdateRequest updateRequest)
    {
        //using var transaction = _db.BeginSchedulingTransaction();
        if (updateRequest == null)
            throw new GameServiceFailureException("Must define a body");

        var targetGame = _db.Games.FirstOrDefault(g => g.Id == id);
        if (targetGame == null)
            throw new GameServiceFailureException($"Game with Id {id} doesn't exist.");

        // update title
        if (updateRequest.Title != null)
        {
            if (string.IsNullOrWhiteSpace(updateRequest.Title))
                throw new GameServiceFailureException("Game title cannot be whitespace.");
            targetGame.Title = updateRequest.Title.Trim();
        }

        // update category
        if (updateRequest.CategoryId.HasValue)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == updateRequest.CategoryId.Value && !c.IsDeleted);
            if (validCategory == null)
                throw new GameServiceFailureException("Invalid Category Id.");
            targetGame.CategoryId = validCategory.Id;
        }

        int totalStock = updateRequest.TotalStock ?? targetGame.TotalStock;
        int availableStock = updateRequest.AvailableStock ?? targetGame.AvailableStock;
        int reservedStock = _db.GameSessions.Count(session => session.GameId == id && !session.IsDeleted);
        
        if (totalStock < reservedStock || availableStock < 0 || availableStock > totalStock - reservedStock)
            throw new GameServiceFailureException("Stock must cover active sessions and cannot exceed total stock.");
        targetGame.TotalStock = totalStock;
        targetGame.AvailableStock = availableStock;

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameServiceFailureException("Failed to update game");
        
        //transaction.Commit();
        return ModelConverter.ConvertGameResponse(targetGame);
    }

    public async Task<bool> DeleteGameAsync(int id,bool isHardDelete = false)
    {
        //using var transaction = _db.BeginSchedulingTransaction();
        var targetGame = _db.Games.FirstOrDefault(g => g.Id == id);
        if (targetGame == null)
            throw new GameServiceFailureException($"Game with Id {id} doesn't exist.");

        //block delete if child exist.
        bool isSessionExist = _db.GameSessions.Any(s => s.GameId == id && (isHardDelete || !s.IsDeleted));

        if (isSessionExist)
            throw new GameServiceFailureException($"Game '{targetGame.Title}' has game session. Try to move or delete them first.");

        //delete
        if (isHardDelete)
        {
            _db.Games.Remove(targetGame);
        }
        else
        {
            targetGame.IsDeleted = true;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameServiceFailureException("Failed to delete game");

        return true;
        //transaction.Commit();
    }

}

public class GameServiceFailureException : Exception
{
    public GameServiceFailureException(string message) : base(message)
    {
    }
}
