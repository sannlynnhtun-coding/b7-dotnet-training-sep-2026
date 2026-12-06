using Microsoft.AspNetCore.Mvc;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;
using Sep2026.RecipeAndPantryFinder.NLayerTech.Services;

namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IngredientController : ControllerBase
{
    private readonly IIngredientService _ingredientService;

    public IngredientController(IIngredientService ingredientService)
    {
        _ingredientService = ingredientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetIngredients()
    {
        var items = await _ingredientService.GetIngredientsAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetIngredient(int id)
    {
        var item = await _ingredientService.GetIngredientByIdAsync(id);
        if (item == null)
        {
            return NotFound($"Ingredient with id {id} not found for recipe.");
        }
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> CreateIngredient(
        [FromQuery, Range(1, int.MaxValue)] int recipeId,
        IngredientCreateRequestModel request)
    {
        #region Create the ingredient and report the outcome

        var id = await _ingredientService.CreateIngredientAsync(recipeId, request);

        if (id is null)
        {
            return NotFound($"Recipe with id {recipeId} not found.");
        }

        return Ok(new
        {
            Message = "Ingredient created successfully.",
            Id = id.Value
        });

        #endregion
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateIngredient(int id, IngredientUpdateRequestModel request)
    {
        #region Update the ingredient and report the outcome

        var result = await _ingredientService.UpdateIngredientAsync(id, request);

        if (result == IngredientUpdateResult.IngredientNotFound)
        {
            return NotFound($"Ingredient with id {id} not found");
        }

        if (result == IngredientUpdateResult.RecipeNotFound)
        {
            return NotFound($"Recipe with id {request.RecipeId} not found.");
        }

        return Ok("Ingredient updated successfully.");

        #endregion
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIngredient(int id)
    {
        var deleted = await _ingredientService.DeleteIngredientAsync(id);
        if (!deleted)
        {
            return NotFound($"Ingredient with id {id} not found .");
        }
        return Ok("Ingredient deleted successfully.");
    }
}
