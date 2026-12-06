namespace Sep2026.RecipeAndPantryFinder.NLayerTech.Models.Request;

public class PantryItemCreateRequestModel
{
    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = null!;

    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(50)]
    public string Unit { get; set; } = null!;
}
