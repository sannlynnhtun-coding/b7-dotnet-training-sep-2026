using System.ComponentModel.DataAnnotations;

namespace Sep2026.GameShop.Domain.Models;

public class ConsoleCategoryResponse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal HourlyPrice { get; set; }
    public bool IsDeleted { get; set; }
}

public class CreateConsoleCategoryRequest
{
    [Required]
    [StringLength(50)]
    public string? Name { get; set; }
    [Range(typeof(decimal), "5000", "9999999999999999.99")]
    public decimal HourlyPrice { get; set; }
}

public class UpdateConsoleCategoryRequest
{
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }
    [Range(typeof(decimal), "5000", "9999999999999999.99")]
    public decimal? HourlyPrice { get; set; }
}
