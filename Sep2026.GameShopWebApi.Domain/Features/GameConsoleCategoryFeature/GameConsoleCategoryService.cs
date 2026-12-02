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
    public async Task<ConsoleCategoryModel.Response> GetGameConsoleCategoryByIdAsync(int id)
    {
        ConsoleCategory? category = await _db.ConsoleCategories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            throw new GameConsoleCategoryServiceFailureException($"Game Console Category with ID {id} is not found");

        var response = ModelConverter.ConvertConsoleCategoryResponse(category);
        return response;
    }
    public async Task<ConsoleCategoryModel.Response> CreateCosoleCategoryAsync(ConsoleCategoryModel.CreateRequest createRequest)
    {
        if (createRequest == null) { throw new GameConsoleCategoryServiceFailureException("Must define a body"); }

        if (string.IsNullOrWhiteSpace(createRequest.Name)) { throw new GameConsoleCategoryServiceFailureException("Category's name must be defined"); }

        if (createRequest.HourlyPrice < 5000m) { throw new GameConsoleCategoryServiceFailureException("Hourly price should have minimum 5000mmk"); }

        var newCategory = new ConsoleCategory
        {
            HourlyRate = createRequest.HourlyPrice,
            Name = createRequest.Name.Trim(),
            IsDeleted = false,
        };

        _db.ConsoleCategories.Add(newCategory);
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameConsoleCategoryServiceFailureException("Fail to create new console category");

        return ModelConverter.ConvertConsoleCategoryResponse(newCategory);

    }

    public async Task<ConsoleCategoryModel.Response> UpdateConsoleCategoryAsync(int id, ConsoleCategoryModel.UpdateRequest updateRequest)
    {
        //  using var transaction = _db.BeginSchedulingTransaction();

        var targetCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == id);

        if (targetCategory == null) { throw new GameConsoleCategoryServiceFailureException("Console category with this Id doesn't exist"); }

        if (updateRequest.Name != null)
        {
            if (string.IsNullOrWhiteSpace(updateRequest.Name))
                throw new GameConsoleCategoryServiceFailureException("Category name cannot be whitespace.");
            targetCategory.Name = updateRequest.Name.Trim();
        }

        if (updateRequest.HourlyPrice.HasValue)
        {
            if (updateRequest.HourlyPrice.Value < 5000m)
                throw new GameConsoleCategoryServiceFailureException("Hourly price should have minimum 5000mmk");
            targetCategory.HourlyRate = updateRequest.HourlyPrice.Value;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameConsoleCategoryServiceFailureException("Fail to update console category");
        //transaction.Commit();
        return ModelConverter.ConvertConsoleCategoryResponse(targetCategory);

    }
    public async Task<bool> DeleteConsoleCategoryAsync(int id, bool isHardDelete = false)
    {
        // using var transaction = _db.BeginSchedulingTransaction();
        var targetCategory = _db.ConsoleCategories.FirstOrDefault(c => c.Id == id);
        if (targetCategory == null)
            throw new GameConsoleCategoryServiceFailureException($"Game console category with Id {id} is not found.");
        //block delete operation if childs exsit.
        bool isConsolesExist = _db.GameConsoles
            .Any(console =>
                console.CategoryId == targetCategory.Id &&
                (isHardDelete || !console.IsDeleted));
        if (isConsolesExist)
            throw new GameConsoleCategoryServiceFailureException("Cannot delete category because there are consoles associated with it.");
        if (isHardDelete)
            _db.ConsoleCategories.Remove(targetCategory);
        else
            targetCategory.IsDeleted = true;
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameConsoleCategoryServiceFailureException("Fail to delete console category");
        //transaction.Commit();
        return true;
    }
}
public class GameConsoleCategoryServiceFailureException : Exception
{
    public GameConsoleCategoryServiceFailureException(string message) : base(message)
    {
    }
}
