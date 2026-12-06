namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.CustomerFeature;

public class CustomerRequestModel
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(254)]
    public string? Email { get; set; }
}

public class CustomerResponseModel
{
    public int CustomerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public bool DeleteFlag { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
