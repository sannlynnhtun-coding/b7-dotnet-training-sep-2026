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
            throw new GameConsoleServiceFailureException($"Game Console with ID {id} is not found");

        var response = ModelConverter.ConvertGameConsoleResponse(gameConsole);
        return response;
    }

    public async Task<GameConsoleModel.Response> CreateGameConsoleAsync(GameConsoleModel.CreateRequest createRequest)
    {
        //using var transaction = _db.BeginSchedulingTransaction();

        if (createRequest.CategoryId < 1)
            throw new GameConsoleServiceFailureException("Invalid Category Id");


        var validCategory = await _db.ConsoleCategories
            .FirstOrDefaultAsync(category => category.Id == createRequest.CategoryId && !category.IsDeleted);

        if (validCategory == null)
            throw new GameConsoleServiceFailureException("Invalid Category Id");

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
            throw new GameConsoleServiceFailureException("Fail to create new game console");

        //transaction.Commit();
        return ModelConverter.ConvertGameConsoleResponse(newGameConsole);

    }
    public async Task<GameConsoleModel.Response> UpdateGameConsoleAsync(int id, GameConsoleModel.UpdateRequest updateRequest)
    {
        // using var transaction = _db.BeginSchedulingTransaction();

        if (updateRequest == null)
            throw new GameConsoleServiceFailureException("Must define a body");

        var targetConsole = await _db.GameConsoles.FirstOrDefaultAsync(c => c.Id == id);
        if (targetConsole == null)
            throw new GameConsoleServiceFailureException("Console not found");

        //update consoleNumber
        if (updateRequest.ConsoleNumber != null)
        {
            string consoleNumber = updateRequest.ConsoleNumber.Trim();
            if (consoleNumber.Length == 0 || consoleNumber.Length > 20)
                throw new GameConsoleServiceFailureException("Console number must contain 1 to 20 characters.");
            if (_db.GameConsoles.Any(console => console.Id != id && console.ConsoleNumber == consoleNumber))
                throw new GameConsoleServiceFailureException("Console number already exists.");
            targetConsole.ConsoleNumber = consoleNumber;
        }

        //update currentStatus
        if (updateRequest.CurrentStatus != null)
        {
            if (!IsValidConsoleStatus(updateRequest.CurrentStatus))
                throw new GameConsoleServiceFailureException("Invalid console status.");
            targetConsole.CurrentStatus = updateRequest.CurrentStatus;
        }

        //update category
        // Changing category allocates an unused console number.
        if (updateRequest.CategoryId.HasValue && updateRequest.CategoryId.Value < 1)
            throw new GameConsoleServiceFailureException("Invalid Category Id.");
        if (updateRequest.CategoryId.HasValue && updateRequest.CategoryId.Value != targetConsole.CategoryId)
        {
            var validCategory = _db.ConsoleCategories.FirstOrDefault(category => category.Id == updateRequest.CategoryId && !category.IsDeleted);
            if (validCategory == null)
                throw new GameConsoleServiceFailureException("Invalid Category Id.");
            targetConsole.CategoryId = validCategory.Id;
            targetConsole.ConsoleNumber = NextConsoleNumber(validCategory.Name);
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameConsoleServiceFailureException("Fail to update game console");

        return ModelConverter.ConvertGameConsoleResponse(targetConsole);
        //  transaction.Commit();
    }

    public async Task<bool> DeleteGameConsoleAsync(int id, bool isHardDelete = false)
    {
        // using var transaction = _db.BeginSchedulingTransaction();
        var targetConsole = _db.GameConsoles.FirstOrDefault(g => g.Id == id);

        if (targetConsole == null)
            throw new GameConsoleServiceFailureException($"Game console with Id {id} is not found.");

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
            throw new GameConsoleServiceFailureException($"Console with Id {id} having  bookings or sessions.\nTry to delete or move them first.");

        //delete
        if (isHardDelete)
        {
            _db.GameConsoles.Remove(targetConsole);
        }

        else
            targetConsole.IsDeleted = true;

        int status = await _db.SaveChangesAsync();

        if (status <= 0)
            throw new GameConsoleServiceFailureException("Fail to delete game console");

        // transaction.Commit();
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
public class GameConsoleServiceFailureException : Exception
{
    public GameConsoleServiceFailureException(string message) : base(message)
    {
    }
}