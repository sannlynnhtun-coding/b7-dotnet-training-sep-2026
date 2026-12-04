/*
    InventoryManagementDB
    SQL Server / SSMS script
    Creates the 8 tables and inserts beginner-friendly sample data.

    IMPORTANT:
    - Run this script while InventoryManagementDB is selected.
    - This is intended for a NEW/EMPTY database. Do not run the seed section
      repeatedly, or duplicate sample transactions will be created.
    - StockTransactions is an append-only history table.
*/

USE InventoryManagementDB;
GO

/* =========================================================
   PART 1 - CREATE TABLES
   ========================================================= */

-- 1. Categories
CREATE TABLE dbo.Categories
(
    CategoryID   INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Categories PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
        CONSTRAINT UQ_Categories_CategoryName UNIQUE,
    Description  NVARCHAR(255) NULL,
    IsActive     BIT NOT NULL
        CONSTRAINT DF_Categories_IsActive DEFAULT (1),
    CreatedAt    DATETIME2 NOT NULL
        CONSTRAINT DF_Categories_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt    DATETIME2 NULL,
    CreatedBy    INT NULL,
    UpdatedBy    INT NULL
);
GO

-- 2. Suppliers
CREATE TABLE dbo.Suppliers
(
    SupplierID    INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Suppliers PRIMARY KEY,
    SupplierName  NVARCHAR(150) NOT NULL,
    ContactPerson NVARCHAR(100) NULL,
    Phone         NVARCHAR(30) NULL,
    Email         NVARCHAR(100) NULL,
    Address       NVARCHAR(255) NULL,
    IsActive      BIT NOT NULL
        CONSTRAINT DF_Suppliers_IsActive DEFAULT (1),
    CreatedAt     DATETIME2 NOT NULL
        CONSTRAINT DF_Suppliers_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt     DATETIME2 NULL,
    CreatedBy     INT NULL,
    UpdatedBy     INT NULL
);
GO

-- 3. Products
CREATE TABLE dbo.Products
(
    ProductID     INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Products PRIMARY KEY,
    ProductName   NVARCHAR(150) NOT NULL,
    SKU           NVARCHAR(50) NOT NULL
        CONSTRAINT UQ_Products_SKU UNIQUE,
    CategoryID    INT NOT NULL,
    UnitPrice     DECIMAL(18,2) NOT NULL,
    StockQuantity INT NOT NULL
        CONSTRAINT DF_Products_StockQuantity DEFAULT (0),
    MinimumStock  INT NOT NULL
        CONSTRAINT DF_Products_MinimumStock DEFAULT (0),
    IsActive      BIT NOT NULL
        CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CreatedAt     DATETIME2 NOT NULL
        CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt     DATETIME2 NULL,
    CreatedBy     INT NULL,
    UpdatedBy     INT NULL,

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID),
    CONSTRAINT CK_Products_UnitPrice CHECK (UnitPrice >= 0),
    CONSTRAINT CK_Products_StockQuantity CHECK (StockQuantity >= 0),
    CONSTRAINT CK_Products_MinimumStock CHECK (MinimumStock >= 0)
);
GO

-- 4. Purchases (header)
CREATE TABLE dbo.Purchases
(
    PurchaseID  INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Purchases PRIMARY KEY,
    SupplierID  INT NOT NULL,
    PurchaseDate DATETIME2 NOT NULL
        CONSTRAINT DF_Purchases_PurchaseDate DEFAULT (SYSDATETIME()),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status      NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Purchases_Status DEFAULT (N'Pending'),
    CreatedAt   DATETIME2 NOT NULL
        CONSTRAINT DF_Purchases_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt   DATETIME2 NULL,
    CreatedBy   INT NULL,
    UpdatedBy   INT NULL,

    CONSTRAINT FK_Purchases_Suppliers
        FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers(SupplierID),
    CONSTRAINT CK_Purchases_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Purchases_Status
        CHECK (Status IN (N'Pending', N'Completed', N'Cancelled'))
);
GO

-- 5. PurchaseDetails (line items)
CREATE TABLE dbo.PurchaseDetails
(
    PurchaseDetailID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_PurchaseDetails PRIMARY KEY,
    PurchaseID       INT NOT NULL,
    ProductID        INT NOT NULL,
    Quantity         INT NOT NULL,
    UnitCost         DECIMAL(18,2) NOT NULL,
    SubTotal         DECIMAL(18,2) NOT NULL,
    CreatedAt        DATETIME2 NOT NULL
        CONSTRAINT DF_PurchaseDetails_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy        INT NULL,

    CONSTRAINT FK_PurchaseDetails_Purchases
        FOREIGN KEY (PurchaseID) REFERENCES dbo.Purchases(PurchaseID),
    CONSTRAINT FK_PurchaseDetails_Products
        FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT CK_PurchaseDetails_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_PurchaseDetails_UnitCost CHECK (UnitCost >= 0),
    CONSTRAINT CK_PurchaseDetails_SubTotal CHECK (SubTotal >= 0)
);
GO

-- 6. Sales (header)
CREATE TABLE dbo.Sales
(
    SaleID      INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Sales PRIMARY KEY,
    SaleDate    DATETIME2 NOT NULL
        CONSTRAINT DF_Sales_SaleDate DEFAULT (SYSDATETIME()),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status      NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Sales_Status DEFAULT (N'Pending'),
    CreatedAt   DATETIME2 NOT NULL
        CONSTRAINT DF_Sales_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt   DATETIME2 NULL,
    CreatedBy   INT NULL,
    UpdatedBy   INT NULL,

    CONSTRAINT CK_Sales_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Sales_Status
        CHECK (Status IN (N'Pending', N'Completed', N'Cancelled'))
);
GO

-- 7. SaleDetails (line items)
CREATE TABLE dbo.SaleDetails
(
    SaleDetailID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_SaleDetails PRIMARY KEY,
    SaleID       INT NOT NULL,
    ProductID    INT NOT NULL,
    Quantity     INT NOT NULL,
    UnitPrice    DECIMAL(18,2) NOT NULL,
    SubTotal     DECIMAL(18,2) NOT NULL,
    CreatedAt    DATETIME2 NOT NULL
        CONSTRAINT DF_SaleDetails_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy    INT NULL,

    CONSTRAINT FK_SaleDetails_Sales
        FOREIGN KEY (SaleID) REFERENCES dbo.Sales(SaleID),
    CONSTRAINT FK_SaleDetails_Products
        FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT CK_SaleDetails_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_SaleDetails_UnitPrice CHECK (UnitPrice >= 0),
    CONSTRAINT CK_SaleDetails_SubTotal CHECK (SubTotal >= 0)
);
GO

-- 8. StockTransactions (stock movement history)
CREATE TABLE dbo.StockTransactions
(
    TransactionID   INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_StockTransactions PRIMARY KEY,
    ProductID       INT NOT NULL,
    TransactionType NVARCHAR(20) NOT NULL,
    Quantity        INT NOT NULL,
    PurchaseID      INT NULL,
    SaleID          INT NULL,
    TransactionDate DATETIME2 NOT NULL
        CONSTRAINT DF_StockTransactions_TransactionDate DEFAULT (SYSDATETIME()),
    Remarks         NVARCHAR(255) NULL,
    CreatedAt       DATETIME2 NOT NULL
        CONSTRAINT DF_StockTransactions_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy       INT NULL,

    CONSTRAINT FK_StockTransactions_Products
        FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT FK_StockTransactions_Purchases
        FOREIGN KEY (PurchaseID) REFERENCES dbo.Purchases(PurchaseID),
    CONSTRAINT FK_StockTransactions_Sales
        FOREIGN KEY (SaleID) REFERENCES dbo.Sales(SaleID),
    CONSTRAINT CK_StockTransactions_Type
        CHECK (TransactionType IN (N'IN', N'OUT', N'ADJUSTMENT')),
    CONSTRAINT CK_StockTransactions_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_StockTransactions_Reference
        CHECK
        (
            (TransactionType = N'IN' AND PurchaseID IS NOT NULL AND SaleID IS NULL)
            OR
            (TransactionType = N'OUT' AND SaleID IS NOT NULL AND PurchaseID IS NULL)
            OR
            (TransactionType = N'ADJUSTMENT' AND PurchaseID IS NULL AND SaleID IS NULL)
        )
);
GO

/* =========================================================
   PART 2 - INSERT SAMPLE / SEED DATA
   Run this section once, after the tables have been created.
   ========================================================= */

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Categories
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES
        (N'Keyboards', N'Computer keyboards'),
        (N'Mice', N'Computer mice and pointing devices'),
        (N'Monitors', N'Computer displays'),
        (N'Accessories', N'Cables, hubs and other accessories');

    -- Suppliers
    INSERT INTO dbo.Suppliers
        (SupplierName, ContactPerson, Phone, Email, Address)
    VALUES
        (N'Yangon Tech Supply', N'Ko Aung', N'09-450000001',
         N'sales@yangontech.example', N'Yangon, Myanmar'),
        (N'Myanmar Computer Trading', N'Ma Su', N'09-450000002',
         N'info@mmcomputer.example', N'Yangon, Myanmar'),
        (N'Golden Digital Distribution', N'U Min', N'09-450000003',
         N'contact@goldendigital.example', N'Mandalay, Myanmar');

    -- Products. Initial StockQuantity is zero; purchase/sale records below
    -- will be reflected in the final stock quantities.
    INSERT INTO dbo.Products
        (ProductName, SKU, CategoryID, UnitPrice, StockQuantity, MinimumStock)
    VALUES
        (N'Logitech K120 Keyboard', N'KEY-LOG-K120',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Keyboards'),
         25000.00, 0, 5),
        (N'Fantech MK853 Keyboard', N'KEY-FAN-MK853',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Keyboards'),
         65000.00, 0, 3),
        (N'Logitech B100 Mouse', N'MOU-LOG-B100',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Mice'),
         12000.00, 0, 5),
        (N'Logitech M185 Wireless Mouse', N'MOU-LOG-M185',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Mice'),
         35000.00, 0, 3),
        (N'Dell 24-inch Monitor', N'MON-DEL-24',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Monitors'),
         420000.00, 0, 2),
        (N'USB-C Hub 6-in-1', N'ACC-USBC-6IN1',
         (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'Accessories'),
         55000.00, 0, 4);

    DECLARE @SupplierID INT =
        (SELECT SupplierID FROM dbo.Suppliers WHERE SupplierName = N'Yangon Tech Supply');

    DECLARE @PurchaseID INT;
    DECLARE @SaleID INT;

    -- One completed purchase: 10 units of each product.
    INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Status)
    VALUES (@SupplierID, DATEADD(DAY, -7, SYSDATETIME()), 6120000.00, N'Completed');

    SET @PurchaseID = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.PurchaseDetails
        (PurchaseID, ProductID, Quantity, UnitCost, SubTotal)
    SELECT @PurchaseID, p.ProductID, v.Quantity, v.UnitCost, v.Quantity * v.UnitCost
    FROM
    (
        VALUES
            (N'KEY-LOG-K120', 10, CONVERT(DECIMAL(18,2), 18000.00)),
            (N'KEY-FAN-MK853', 10, CONVERT(DECIMAL(18,2), 48000.00)),
            (N'MOU-LOG-B100', 10, CONVERT(DECIMAL(18,2), 8000.00)),
            (N'MOU-LOG-M185', 10, CONVERT(DECIMAL(18,2), 25000.00)),
            (N'MON-DEL-24', 10, CONVERT(DECIMAL(18,2), 350000.00)),
            (N'ACC-USBC-6IN1', 10, CONVERT(DECIMAL(18,2), 40000.00))
    ) AS v(SKU, Quantity, UnitCost)
    INNER JOIN dbo.Products AS p ON p.SKU = v.SKU;

    -- One completed sale: selected quantities sold from the purchased stock.
    INSERT INTO dbo.Sales (SaleDate, TotalAmount, Status)
    VALUES (DATEADD(DAY, -1, SYSDATETIME()), 1084000.00, N'Completed');

    SET @SaleID = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.SaleDetails
        (SaleID, ProductID, Quantity, UnitPrice, SubTotal)
    SELECT @SaleID, p.ProductID, v.Quantity, v.UnitPrice, v.Quantity * v.UnitPrice
    FROM
    (
        VALUES
            (N'KEY-LOG-K120', 2, CONVERT(DECIMAL(18,2), 25000.00)),
            (N'MOU-LOG-B100', 3, CONVERT(DECIMAL(18,2), 12000.00)),
            (N'MOU-LOG-M185', 1, CONVERT(DECIMAL(18,2), 35000.00)),
            (N'ACC-USBC-6IN1', 2, CONVERT(DECIMAL(18,2), 55000.00))
    ) AS v(SKU, Quantity, UnitPrice)
    INNER JOIN dbo.Products AS p ON p.SKU = v.SKU;

    -- Stock IN history for each purchased product.
    INSERT INTO dbo.StockTransactions
        (ProductID, TransactionType, Quantity, PurchaseID, Remarks)
    SELECT pd.ProductID, N'IN', pd.Quantity, @PurchaseID, N'Stock received from supplier'
    FROM dbo.PurchaseDetails AS pd
    WHERE pd.PurchaseID = @PurchaseID;

    -- Stock OUT history for each sold product.
    INSERT INTO dbo.StockTransactions
        (ProductID, TransactionType, Quantity, SaleID, Remarks)
    SELECT sd.ProductID, N'OUT', sd.Quantity, @SaleID, N'Sold to customer'
    FROM dbo.SaleDetails AS sd
    WHERE sd.SaleID = @SaleID;

    -- Update current stock: purchased quantity minus sold quantity.
    UPDATE p
    SET
        p.StockQuantity = ISNULL(purchased.TotalPurchased, 0)
                        - ISNULL(sold.TotalSold, 0),
        p.UpdatedAt = SYSDATETIME()
    FROM dbo.Products AS p
    OUTER APPLY
    (
        SELECT SUM(pd.Quantity) AS TotalPurchased
        FROM dbo.PurchaseDetails AS pd
        WHERE pd.ProductID = p.ProductID
    ) AS purchased
    OUTER APPLY
    (
        SELECT SUM(sd.Quantity) AS TotalSold
        FROM dbo.SaleDetails AS sd
        WHERE sd.ProductID = p.ProductID
    ) AS sold;

    COMMIT TRANSACTION;
    PRINT 'Seed data inserted successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

/* =========================================================
   PART 3 - VERIFY THE SAMPLE DATA
   ========================================================= */

SELECT * FROM dbo.Categories;
SELECT * FROM dbo.Suppliers;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Purchases;
SELECT * FROM dbo.PurchaseDetails;
SELECT * FROM dbo.Sales;
SELECT * FROM dbo.SaleDetails;
SELECT * FROM dbo.StockTransactions;

-- Helpful stock summary
SELECT
    p.ProductID,
    p.ProductName,
    p.SKU,
    p.StockQuantity,
    p.MinimumStock,
    CASE
        WHEN p.StockQuantity <= p.MinimumStock THEN N'Low Stock'
        ELSE N'In Stock'
    END AS StockStatus
FROM dbo.Products AS p
ORDER BY p.ProductID;
GO
