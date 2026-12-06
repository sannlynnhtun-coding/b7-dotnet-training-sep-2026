using System;
using System.Collections.Generic;

namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

public partial class TbKhstore
{
    public int Khstoreid { get; set; }

    public string? Food { get; set; }

    public string? Drink { get; set; }

    public int? Price { get; set; }
}
