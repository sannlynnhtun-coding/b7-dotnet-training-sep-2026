#region Create an isolated LocalDB database

var database = "InventoryStockTest_" + Guid.NewGuid().ToString("N");
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer($@"Server=(localdb)\MSSQLLocalDB;Database={database};Integrated Security=True;TrustServerCertificate=True")
    .Options;

await using var db = new AppDbContext(options);

#endregion

try
{
    #region Seed two products and a supplier

    await db.Database.EnsureCreatedAsync();

    var category = new Category
    {
        CategoryName = "Test category",
        IsActive = true
    };
    var product = new Product
    {
        Category = category,
        ProductName = "Test product",
        Sku = "TEST-1",
        IsActive = true,
        StockQuantity = 10,
        UnitPrice = 5
    };
    var secondProduct = new Product
    {
        Category = category,
        ProductName = "Second product",
        Sku = "TEST-2",
        IsActive = true,
        StockQuantity = 1,
        UnitPrice = 5
    };
    var supplier = new Supplier
    {
        SupplierName = "Test supplier",
        IsActive = true
    };

    db.AddRange(product, secondProduct, supplier);
    await db.SaveChangesAsync();
    db.ChangeTracker.Clear();

    #endregion

    #region Prevent overselling across simultaneous sales

    var sale = new SaleRequest
    {
        Items =
        [
            new()
            {
                ProductId = product.ProductId,
                Quantity = 3
            },
            new()
            {
                ProductId = product.ProductId,
                Quantity = 3
            }
        ]
    };
    var sales = await RunConcurrentlyAsync(8, async () =>
    {
        await using var requestDb = new AppDbContext(options);
        return await new SaleService(requestDb).CreateAsync(sale);
    });

    var stock = await ReadStockAsync(db, product.ProductId);
    var saleCount = await db.Sales.CountAsync();
    var sold = await db.StockTransactions.SumAsync(x => x.Quantity);
    var successfulSales = sales.Count(x => x is not null);
    if (successfulSales != 1 || stock != 4 || saleCount != 1 || sold != 6)
    {
        throw new InvalidOperationException(
            $"Expected one sale, four units in stock, and six recorded sold units. Received {successfulSales} successful requests, {saleCount} sales, {stock} stock, and {sold} sold units.");
    }

    #endregion

    #region Roll back changes when a later item is invalid

    var rejectedSale = await new SaleService(db).CreateAsync(new SaleRequest
    {
        Items =
        [
            new()
            {
                ProductId = product.ProductId,
                Quantity = 2
            },
            new()
            {
                ProductId = secondProduct.ProductId,
                Quantity = 2
            }
        ]
    });
    var rejectedPurchase = await new PurchaseService(db).CreateAsync(new PurchaseRequest
    {
        SupplierId = supplier.SupplierId,
        Items =
        [
            new()
            {
                ProductId = product.ProductId,
                Quantity = 2,
                UnitCost = 3
            },
            new()
            {
                ProductId = int.MaxValue,
                Quantity = 2,
                UnitCost = 3
            }
        ]
    });

    stock = await ReadStockAsync(db, product.ProductId);
    saleCount = await db.Sales.CountAsync();
    var purchaseCount = await db.Purchases.CountAsync();
    var movementCount = await db.StockTransactions.CountAsync();
    if (rejectedSale is not null || rejectedPurchase is not null || stock != 4 || saleCount != 1 || purchaseCount != 0 || movementCount != 2)
    {
        throw new InvalidOperationException("A rejected request left a partial stock change, record, or movement.");
    }

    #endregion

    #region Preserve every stock increment across simultaneous purchases

    var purchase = new PurchaseRequest
    {
        SupplierId = supplier.SupplierId,
        Items =
        [
            new()
            {
                ProductId = product.ProductId,
                Quantity = 3,
                UnitCost = 2
            }
        ]
    };
    var purchases = await RunConcurrentlyAsync(8, async () =>
    {
        await using var requestDb = new AppDbContext(options);
        return await new PurchaseService(requestDb).CreateAsync(purchase);
    });

    stock = await ReadStockAsync(db, product.ProductId);
    purchaseCount = await db.Purchases.CountAsync();
    var received = await db.StockTransactions.Where(x => x.TransactionType == "IN").SumAsync(x => x.Quantity);
    if (purchases.Any(x => x is null) || stock != 28 || purchaseCount != 8 || received != 24)
    {
        throw new InvalidOperationException("Concurrent purchases lost stock changes or movement entries.");
    }

    #endregion

    #region Apply an absolute stock update after another context records a sale

    var trackedProduct = await db.Products.SingleAsync(x => x.ProductId == product.ProductId);
    await using var saleDb = new AppDbContext(options);
    var laterSale = await new SaleService(saleDb).CreateAsync(sale);
    if (laterSale is null)
    {
        throw new InvalidOperationException("The sale before the absolute stock change was rejected.");
    }

    var updatedProduct = await new ProductService(db).UpdateAsync(product.ProductId, new ProductRequest
    {
        CategoryId = category.CategoryId,
        ProductName = product.ProductName,
        Sku = product.Sku,
        StockQuantity = trackedProduct.StockQuantity,
        UnitPrice = product.UnitPrice
    });
    stock = await ReadStockAsync(db, product.ProductId);
    if (updatedProduct?.StockQuantity != 28 || stock != 28)
    {
        throw new InvalidOperationException("The absolute stock update was skipped because the requested value matched a stale read.");
    }

    #endregion

    Console.WriteLine("PASS: concurrent sales and purchases, rollback of invalid later items, and absolute stock updates.");
}
finally
{
    await db.Database.EnsureDeletedAsync();
}

static async Task<T[]> RunConcurrentlyAsync<T>(int count, Func<Task<T>> action)
{
    var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var tasks = Enumerable.Range(0, count).Select(async _ =>
    {
        await start.Task;
        return await action();
    }).ToArray();

    start.SetResult();
    return await Task.WhenAll(tasks);
}

static Task<int> ReadStockAsync(AppDbContext db, int productId)
{
    return db.Products
        .Where(x => x.ProductId == productId)
        .Select(x => x.StockQuantity)
        .SingleAsync();
}
