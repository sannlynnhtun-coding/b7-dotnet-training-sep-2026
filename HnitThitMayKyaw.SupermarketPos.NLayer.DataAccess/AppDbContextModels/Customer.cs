using System;
using System.Collections.Generic;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.DataAccess.AppDbContextModels;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public bool DeleteFlag { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
