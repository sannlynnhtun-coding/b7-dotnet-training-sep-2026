using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShopWebApi.Domain.Features.GameConsoleCategoryFeature;

public class GameConsoleCategoryService : IGameConsoleCategoryService
{
    private readonly GameShopAppDbContext _db;
    public GameConsoleCategoryService(GameShopAppDbContext gameShopAppDbContext)
    {
        _db = gameShopAppDbContext;
    }

    public async Task<List<ConsoleCategoryModel.Response>> GetAllGameConsoleCategoriesAsync()
    {
        List<ConsoleCategory> categories = await _db.ConsoleCategories.ToListAsync();
        List<ConsoleCategoryModel.Response> responses = categories.Select(ModelConverter.ConvertConsoleCategoryResponse).ToList();
        return responses;
    }
    public async Task<ConsoleCategoryModel.Response?> GetGameConsoleCategoryByIdAsync(int id)
    {
        ConsoleCategory? category = await _db.ConsoleCategories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            return null;

        var response = ModelConverter.ConvertConsoleCategoryResponse(category);
        return response;
    }
    public async Task<ConsoleCategoryModel.Response> CreateCosoleCategoryAsync(ConsoleCategoryModel.CreateRequest createRequest)
    {
        if (createRequest == null) { throw new GameShopServiceException("Must define a body"); }

        if (string.IsNullOrWhiteSpace(createRequest.Name)) { throw new GameShopServiceException("Category's name must be defined"); }

        if (createRequest.HourlyPrice < 5000m) { throw new GameShopServiceException("Hourly price should have minimum 5000mmk"); }

        var newCategory = new ConsoleCategory
        {
            HourlyRate = createRequest.HourlyPrice,
            Name = createRequest.Name.Trim(),
            IsDeleted = false,
        };

        _db.ConsoleCategories.Add(newCategory);
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to create new console category");


        return ModelConverter.ConvertConsoleCategoryResponse(newCategory);

    }

    public async Task<ConsoleCategoryModel.Response> UpdateConsoleCategoryAsync(int id, ConsoleCategoryModel.UpdateRequest updateRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();

        var targetCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == id);

        if (targetCategory == null) { throw new GameShopServiceException("Console category with this Id doesn't exsit", GameShopFailure.NotFound); }

        if (updateRequest.Name != null)
        {
            if (string.IsNullOrWhiteSpace(updateRequest.Name))
                throw new GameShopServiceException("Category name cannot be whitespace.");
            targetCategory.Name = updateRequest.Name.Trim();
        }

        if (updateRequest.HourlyPrice.HasValue)
        {
            if (updateRequest.HourlyPrice.Value < 5000m)
                throw new GameShopServiceException("Hourly price should have minimum 5000mmk");
            targetCategory.HourlyRate = updateRequest.HourlyPrice.Value;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to update.");

        await transaction.CommitAsync();
        return ModelConverter.ConvertConsoleCategoryResponse(targetCategory);

    }
    public async Task<bool> DeleteConsoleCategoryAsync(int id, bool isHardDelete = false)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        var targetCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == id);
        if (targetCategory == null)
            throw new GameShopServiceException("Category with this Id doesn't exsit", GameShopFailure.NotFound);
        //block delete operation if childs exsit.
        bool isConsolesExist = _db.GameConsoles
            .Any(console =>
                console.CategoryId == targetCategory.Id &&
                (isHardDelete || !console.IsDeleted));
        var hasGames = await _db.Games.AnyAsync(game =>
            game.CategoryId == targetCategory.Id && (isHardDelete || !game.IsDeleted));

        if (isConsolesExist || hasGames)
        {
            throw new GameShopServiceException($"Category {targetCategory.Name} having consoles and games.Try to remove them first.");
        }

        if (isHardDelete)
            _db.ConsoleCategories.Remove(targetCategory);
        else
            targetCategory.IsDeleted = true;
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to delete");

        await transaction.CommitAsync();
        return true;
    }
}
