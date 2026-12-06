using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Book.DataAccess.AppDbContextModels;

public partial class TblBook
{
    public int BookId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public decimal Price { get; set; }

    public bool DeleteFlag { get; set; }

    public int AuthorId { get; set; }

}
