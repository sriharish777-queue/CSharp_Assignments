IF DB_ID(N'OrderManagementDB') IS NULL
BEGIN
    CREATE DATABASE OrderManagementDB;
END
GO

USE OrderManagementDB;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL
    DROP TABLE dbo.Orders;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
    DROP TABLE dbo.Products;
GO

CREATE TABLE dbo.Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Stock INT NOT NULL CHECK (Stock >= 0),
    UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0)
);
GO

CREATE TABLE dbo.Orders
(
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0),
    OrderDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Orders_Products
        FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
);
GO

INSERT INTO dbo.Products (ProductName, Stock, UnitPrice)
VALUES
    (N'Keyboard', 10, 850.00),
    (N'Mouse', 20, 450.00),
    (N'Monitor', 5, 7500.00);
GO

CREATE OR ALTER VIEW dbo.vw_OrderSummary
AS
SELECT
    o.OrderId,
    o.CustomerName,
    p.ProductName,
    o.ProductId,
    o.Quantity,
    o.UnitPrice,
    CAST(o.Quantity * o.UnitPrice AS DECIMAL(12,2)) AS TotalAmount,
    o.OrderDate
FROM dbo.Orders AS o
INNER JOIN dbo.Products AS p
    ON p.ProductId = o.ProductId;
GO

SELECT * FROM dbo.Products;
SELECT * FROM dbo.Orders;
SELECT * FROM dbo.vw_OrderSummary;
GO
