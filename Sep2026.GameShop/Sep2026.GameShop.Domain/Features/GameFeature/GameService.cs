using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Features.GameFeature;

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
        List<GamesModel.Response> responses = games.Select(ModelConverter.ToGameResponse).ToList();
        return responses;
    }

    public async Task<GamesModel.Response> GetGameByIdAsync(int id)
    {
        Game? game = await _db.Games.FirstOrDefaultAsync(g => g.Id == id);

        if (game == null)
            throw new GameShopServiceException($"Game with Id {id} doesn't exist.", GameShopFailure.NotFound);
        var response = ModelConverter.ToGameResponse(game);

        return response;
    }

    public async Task<GamesModel.Response> CreateGameAsync(GamesModel.CreateRequest createRequest) {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        if (createRequest == null)
            throw new GameShopServiceException("Must define a body");

        if (string.IsNullOrWhiteSpace(createRequest.Title))
            throw new GameShopServiceException("Game title must be defined");

        if (createRequest.TotalStock < 1)
            throw new GameShopServiceException("Total stock must be at least 1");

        // validate category if provided
        if (createRequest.CategoryId.HasValue)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == createRequest.CategoryId.Value && !c.IsDeleted);
            if (validCategory == null)
                throw new GameShopServiceException($"Invalid Category Id {createRequest.CategoryId}");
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
            throw new GameShopServiceException("Failed to create new game");

        await transaction.CommitAsync();

        return ModelConverter.ToGameResponse(newGame);


    }

    public async Task<GamesModel.Response> UpdateGameAsync(int id, GamesModel.UpdateRequest updateRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        if (updateRequest == null)
            throw new GameShopServiceException("Must define a body");

        var targetGame = _db.Games.FirstOrDefault(g => g.Id == id);
        if (targetGame == null)
            throw new GameShopServiceException($"Game with Id {id} doesn't exist.", GameShopFailure.NotFound);

        // update title
        if (updateRequest.Title != null)
        {
            if (string.IsNullOrWhiteSpace(updateRequest.Title))
                throw new GameShopServiceException("Game title cannot be whitespace.");
            targetGame.Title = updateRequest.Title.Trim();
        }

        // update category
        if (updateRequest.CategoryId.HasValue)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == updateRequest.CategoryId.Value && !c.IsDeleted);
            if (validCategory == null)
                throw new GameShopServiceException("Invalid Category Id.");
            targetGame.CategoryId = validCategory.Id;
        }

        int totalStock = updateRequest.TotalStock ?? targetGame.TotalStock;
        int availableStock = updateRequest.AvailableStock ?? targetGame.AvailableStock;

        if (totalStock < availableStock || totalStock < 0 || availableStock < 0)
            throw new GameShopServiceException("Invalid stock number");

        //check active game sessions within current time to business our.

        DateTime currentTime = DateTime.Now;
        DateTime businessStartTime = currentTime.Date.AddHours(9);
        DateTime businessEndTime = currentTime.Date.AddHours(17);

        //count session that used this game.
        //check session within current time to business end time.
        int reservedStock = _db.GameSessions
            .Count(session =>
                session.GameId == id &&
                session.IsActive &&
                !session.IsDeleted &&
                session.StartTime < businessEndTime &&
                session.EndTime > businessStartTime
                );
        int validAvailableStock = totalStock - reservedStock;

        if (validAvailableStock < 0 || availableStock > validAvailableStock)
            throw new GameShopServiceException("Stock must cover active sessions and cannot exceed total stock.");

        targetGame.TotalStock = totalStock;
        targetGame.AvailableStock = availableStock;

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Failed to update game");

        await transaction.CommitAsync();

        return ModelConverter.ToGameResponse(targetGame);
    }

    public async Task<bool> DeleteGameAsync(int id,bool isHardDelete = false)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        var targetGame = _db.Games.FirstOrDefault(g => g.Id == id);
        if (targetGame == null)
            throw new GameShopServiceException($"Game with Id {id} doesn't exist.", GameShopFailure.NotFound);

        //block delete if child exist.
        bool isSessionExist = _db.GameSessions.Any(s => s.GameId == id && (isHardDelete || !s.IsDeleted));

        if (isSessionExist)
            throw new GameShopServiceException($"Game '{targetGame.Title}' has game session. Try to move or delete them first.");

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
            throw new GameShopServiceException("Failed to delete game");

        await transaction.CommitAsync();

        return true;
    }

}
