using System;
using System.Collections.Generic;

namespace MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

public partial class StockTransaction
{
    public int TransactionId { get; set; }

    public int ProductId { get; set; }

    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    public int? PurchaseId { get; set; }

    public int? SaleId { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Purchase? Purchase { get; set; }

    public virtual Sale? Sale { get; set; }
}
