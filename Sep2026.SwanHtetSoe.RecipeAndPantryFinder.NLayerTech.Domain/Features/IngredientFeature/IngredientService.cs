using Microsoft.EntityFrameworkCore;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Response;
using Sep2026.SwanHtetSoe.RecipeAndPantryFinder.NLayerTech.Database.Models;

namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Services;

public class IngredientService : IIngredientService
{
    private readonly AppDbContext _db;

    public IngredientService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<IngredientResponseModel>> GetIngredientsAsync()
    {
        return await _db.RecipeIngredients
            .OrderBy(i => i.Id)
            .Select(i => new IngredientResponseModel
            {
                Id = i.Id,
                IngredientName = i.IngredientName,
                Amount = i.Amount,
                Unit = i.Unit
            })
            .ToListAsync();
    }

    public async Task<IngredientResponseModel?> GetIngredientByIdAsync(int id)
    {
        var item = await _db.RecipeIngredients
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null)
        {
            return null;
        }

        return new IngredientResponseModel
        {
            Id = item.Id,
            IngredientName = item.IngredientName,
            Amount = item.Amount,
            Unit = item.Unit
        };
    }

    public async Task<int?> CreateIngredientAsync(int recipeId, IngredientCreateRequestModel request)
    {
        #region Check that the recipe exists

        var recipeExists = await _db.Recipes.AnyAsync(r => r.RecipeId == recipeId);

        if (!recipeExists)
        {
            return null;
        }

        #endregion

        #region Save the ingredient

        var ingredient = new RecipeIngredient
        {
            RecipeId = recipeId,
            IngredientName = request.IngredientName.Trim(),
            Amount = request.Amount,
            Unit = request.Unit.Trim()
        };

        _db.RecipeIngredients.Add(ingredient);
        await _db.SaveChangesAsync();

        return ingredient.Id;

        #endregion
    }

    public async Task<IngredientUpdateResult> UpdateIngredientAsync(int id, IngredientUpdateRequestModel request)
    {
        #region Find the ingredient and validate the requested recipe

        var item = await _db.RecipeIngredients
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
        {
            return IngredientUpdateResult.IngredientNotFound;
        }

        if (request.RecipeId is int recipeId && recipeId != item.RecipeId)
        {
            var recipeExists = await _db.Recipes.AnyAsync(r => r.RecipeId == recipeId);

            if (!recipeExists)
            {
                return IngredientUpdateResult.RecipeNotFound;
            }

            item.RecipeId = recipeId;
        }

        #endregion

        #region Apply and save the update

        if (!string.IsNullOrWhiteSpace(request.IngredientName))
        {
            item.IngredientName = request.IngredientName.Trim();
        }

        if (request.Amount.HasValue && request.Amount.Value >= 0)
        {
            item.Amount = request.Amount.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Unit))
        {
            item.Unit = request.Unit.Trim();
        }

        await _db.SaveChangesAsync();

        return IngredientUpdateResult.Updated;

        #endregion
    }

    public async Task<bool> DeleteIngredientAsync(int id)
    {
        var item = await _db.RecipeIngredients
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null)
        {
            return false;
        }

        _db.RecipeIngredients.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}
