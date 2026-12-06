namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.EmployeeFeature;

public class EmployeeRequestModel
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }
}

public class EmployeeResponseModel
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
