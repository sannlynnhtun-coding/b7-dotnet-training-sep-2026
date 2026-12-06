using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Response;

namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Services;

public interface IIngredientService
{
    Task<List<IngredientResponseModel>> GetIngredientsAsync();

    Task<IngredientResponseModel?> GetIngredientByIdAsync(int id);

    Task<int?> CreateIngredientAsync(int recipeId, IngredientCreateRequestModel request);

    Task<IngredientUpdateResult> UpdateIngredientAsync(int id, IngredientUpdateRequestModel request);

    Task<bool> DeleteIngredientAsync(int id);
}
