namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;

public class IngredientCreateRequestModel
{
    [Required]
    [StringLength(100)]
    public string IngredientName { get; set; } = null!;

    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(50)]
    public string Unit { get; set; } = null!;
}
