using System;
using System.Collections.Generic;

namespace Book.DataAccess.AppDbContextModels;

public partial class TblAuthor
{
    public int AuthorId { get; set; }

    public string AuthorName { get; set; } = null!;

    public bool DeleteFlag { get; set; }

}
