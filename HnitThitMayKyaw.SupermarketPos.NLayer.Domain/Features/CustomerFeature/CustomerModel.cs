namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.CustomerFeature;

public class CustomerRequestModel
{
    public string FirstName { get; set; } = null!;
    public string? LastName { get; set; }
    public string? Phone { get; set; }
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