using System;
using System.Collections.Generic;

namespace Sep2026.SwanHtetSoe.WalletShop.Database.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsAdmin { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
