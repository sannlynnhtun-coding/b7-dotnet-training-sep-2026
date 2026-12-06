using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShopWebApi.Domain.Features.GameConsoleFeature;

public class GameConsoleService : IGameConsoleService
{
    private readonly GameShopAppDbContext _db;
    public GameConsoleService(GameShopAppDbContext gameShopAppDbContext)
    {
        _db = gameShopAppDbContext;
    }
    public async Task<List<GameConsoleModel.Response>> GetallGameConsolesAsync()
    {
        List<GameConsole> gameConsoles = await _db.GameConsoles.ToListAsync();
        List<GameConsoleModel.Response> responses = gameConsoles.Select(ModelConverter.ConvertGameConsoleResponse).ToList();
        return responses;
    }

    public async Task<GameConsoleModel.Response> GetGameConsoleByIdAsync(int id)
    {
        GameConsole? gameConsole = await _db.GameConsoles.FirstOrDefaultAsync(g => g.Id == id);

        if (gameConsole == null)
            throw new GameShopServiceException("No Result", GameShopFailure.NotFound);

        var response = ModelConverter.ConvertGameConsoleResponse(gameConsole);
        return response;
    }

    public async Task<GameConsoleModel.Response> CreateGameConsoleAsync(GameConsoleModel.CreateRequest createRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();

        if (createRequest.CategoryId < 1)
            throw new GameShopServiceException("Invalid Category Id");


        var validCategory = await _db.ConsoleCategories
            .FirstOrDefaultAsync(category => category.Id == createRequest.CategoryId && !category.IsDeleted);

        if (validCategory == null)
            throw new GameShopServiceException("Invalid Category Id");

        //consoleNumber format : PS4-1,PS5-1 etc
        var consoleNumber = NextConsoleNumber(validCategory.Name);
        var newGameConsole = new GameConsole
        {
            CategoryId = validCategory.Id,
            ConsoleNumber = consoleNumber,
            IsDeleted = false,
            CurrentStatus = "Available"

        };

        _db.GameConsoles.Add(newGameConsole);
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to create new game console");

        await transaction.CommitAsync();

        return ModelConverter.ConvertGameConsoleResponse(newGameConsole);

    }
    public async Task<GameConsoleModel.Response> UpdateGameConsoleAsync(int id, GameConsoleModel.UpdateRequest updateRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();

        if (updateRequest == null)
            throw new GameShopServiceException("Must define a body");

        var targetConsole = await _db.GameConsoles.FirstOrDefaultAsync(c => c.Id == id);
        if (targetConsole == null)
            throw new GameShopServiceException("Console not found", GameShopFailure.NotFound);

        //update consoleNumber
        if (updateRequest.ConsoleNumber != null)
        {
            string consoleNumber = updateRequest.ConsoleNumber.Trim();
            if (consoleNumber.Length == 0 || consoleNumber.Length > 20)
                throw new GameShopServiceException("Console number must contain 1 to 20 characters.");
            if (_db.GameConsoles.Any(console => console.Id != id && console.ConsoleNumber == consoleNumber))
                throw new GameShopServiceException("Console number already exists.", GameShopFailure.Conflict);
            targetConsole.ConsoleNumber = consoleNumber;
        }

        //update currentStatus
        if (updateRequest.CurrentStatus != null)
        {
            if (!IsValidConsoleStatus(updateRequest.CurrentStatus))
                throw new GameShopServiceException("Invalid console status.");
            targetConsole.CurrentStatus = updateRequest.CurrentStatus;
        }

        //update category
        // Changing category allocates an unused console number.
        if (updateRequest.CategoryId.HasValue && updateRequest.CategoryId.Value < 1)
            throw new GameShopServiceException("Invalid Category Id.");
        if (updateRequest.CategoryId.HasValue && updateRequest.CategoryId.Value != targetConsole.CategoryId)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(category => category.Id == updateRequest.CategoryId && !category.IsDeleted);
            if (validCategory == null)
                throw new GameShopServiceException("Invalid Category Id.");
            targetConsole.CategoryId = validCategory.Id;
            targetConsole.ConsoleNumber = NextConsoleNumber(validCategory.Name);
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to update.");

        await transaction.CommitAsync();

        return ModelConverter.ConvertGameConsoleResponse(targetConsole);
    }

    public async Task<bool> DeleteGameConsoleAsync(int id, bool isHardDelete = false)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        var targetConsole = _db.GameConsoles.FirstOrDefault(g => g.Id == id);

        if (targetConsole == null)
            throw new GameShopServiceException($"Game console with Id {id} is not found.", GameShopFailure.NotFound);

        //block delete operation if childs exsit.
        bool isBookingsExist = _db.Bookings
            .Any(booking =>
                booking.ConsoleId == targetConsole.Id &&
                (isHardDelete || !booking.IsDeleted));

        bool isSessionsExist = _db.GameSessions
            .Any(gameSession =>
                gameSession.ConsoleId == targetConsole.Id &&
                (isHardDelete || !gameSession.IsDeleted));

        if (isBookingsExist || isSessionsExist)
            throw new GameShopServiceException($"Console with Id {id} having  bookings or sessions.\nTry to delete or move them first.");

        //delete
        if (isHardDelete)
        {
            _db.GameConsoles.Remove(targetConsole);
        }

        else
            targetConsole.IsDeleted = true;

        int status = await _db.SaveChangesAsync();

        if (status <= 0)
            throw new GameShopServiceException("Couldn't delete your request");

        await transaction.CommitAsync();

        return true;
    }

    //Helper function to generate next console number based on category name
    private string NextConsoleNumber(string categoryName)
    {
        int number = 1;
        while (true)
        {
            string suffix = "-" + number;
            string candidate = categoryName[..Math.Min(categoryName.Length, 20 - suffix.Length)] + suffix;
            if (!_db.GameConsoles.Any(console => console.ConsoleNumber == candidate))
                return candidate;
            number++;
        }
    }
    //helper function to check enum
    private bool IsValidConsoleStatus(string inputType)
    {
        List<GameConsoleModel.CurrentStatusTypes> types = Enum.GetValues<GameConsoleModel.CurrentStatusTypes>().ToList();
        bool isValid = types.Any(t => t.ToString().Equals(inputType, StringComparison.OrdinalIgnoreCase));
        return isValid;
    }
}
