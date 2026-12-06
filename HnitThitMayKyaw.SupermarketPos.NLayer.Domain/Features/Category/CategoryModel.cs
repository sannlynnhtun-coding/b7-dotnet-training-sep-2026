namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.Category;

public class CategoryModel
{
}

public class CreateCategoryRequestModel
{
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }
}

public class CreateCategoryResponseModel
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool DeleteFlag { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}