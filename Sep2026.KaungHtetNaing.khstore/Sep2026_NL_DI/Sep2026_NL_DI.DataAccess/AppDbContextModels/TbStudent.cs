using System;
using System.Collections.Generic;

namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

public partial class TbStudent
{
    public int Id { get; set; }

    public string StudentName { get; set; } = null!;
}
