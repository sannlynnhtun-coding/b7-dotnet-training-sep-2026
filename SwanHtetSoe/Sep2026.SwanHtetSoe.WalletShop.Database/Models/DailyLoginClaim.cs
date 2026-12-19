using System;
using System.Collections.Generic;

namespace Sep2026.SwanHtetSoe.WalletShop.Database.Models;

public partial class DailyLoginClaim
{
    public int Id { get; set; }

    public string UserCode { get; set; } = null!;

    public DateTime ClaimDate { get; set; }
}
