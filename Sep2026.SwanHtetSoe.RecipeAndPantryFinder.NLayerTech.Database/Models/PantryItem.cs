using System;
using System.Collections.Generic;

namespace Sep2026.SwanHtetSoe.RecipeAndPantryFinder.NLayerTech.Database.Models;

public partial class PantryItem
{
    public int PantryItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string Unit { get; set; } = null!;
}
