USE OrderManagementDB;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PlaceOrder
    @CustomerName NVARCHAR(100),
    @ProductId INT,
    @Quantity INT,
    @OrderId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AvailableStock INT;
    DECLARE @UnitPrice DECIMAL(10,2);

    IF @Quantity <= 0
        THROW 50003, 'Quantity must be greater than zero.', 1;

    /*
       The C# application starts the SqlTransaction.
       UPDLOCK and HOLDLOCK protect the stock check while that transaction is active.
    */
    SELECT
        @AvailableStock = Stock,
        @UnitPrice = UnitPrice
    FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
    WHERE ProductId = @ProductId;

    IF @AvailableStock IS NULL
        THROW 50002, 'Product does not exist.', 1;

    IF @AvailableStock < @Quantity
        THROW 50001, 'Insufficient stock. Order cannot be placed.', 1;

    UPDATE dbo.Products
    SET Stock = Stock - @Quantity
    WHERE ProductId = @ProductId;

    INSERT INTO dbo.Orders
        (CustomerName, ProductId, Quantity, UnitPrice, OrderDate)
    VALUES
        --(@CustomerName, @ProductId, @Quantity, @UnitPrice, SYSDATETIME());

    SET @OrderId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

--Test manually in SSMS if required:
--DECLARE @NewOrderId INT;
--EXEC dbo.usp_PlaceOrder
--    @CustomerName = N'Test Customer',
--    @ProductId = 1,
--    @Quantity = 2,
--    @OrderId = @NewOrderId OUTPUT;
--SELECT @NewOrderId AS NewOrderId;

