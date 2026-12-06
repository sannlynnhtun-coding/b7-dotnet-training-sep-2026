using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Response;

namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Services;

public interface IPantryService
{
    Task<List<PantryItemResponseModel>> GetPantryItemsAsync();

    Task<PantryItemResponseModel?> GetPantryItemByIdAsync(int id);

    Task<int> CreatePantryItemAsync(PantryItemCreateRequestModel request);

    Task<bool> UpdatePantryItemAsync(int id, PantryItemUpdateRequestModel request);

    Task<bool> DeletePantryItemAsync(int id);
}
