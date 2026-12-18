SET XACT_ABORT ON;
IF OBJECT_ID('dbo.Reviews','U') IS NULL
BEGIN
    CREATE TABLE dbo.Reviews (
        ReviewId int IDENTITY PRIMARY KEY,
        ProductId int NOT NULL REFERENCES dbo.Products(ProductId),
        CustomerId int NOT NULL REFERENCES dbo.Users(UserId),
        Rating int NOT NULL CHECK (Rating BETWEEN 1 AND 5),
        Comment nvarchar(300) NULL,
        ReviewDate datetime NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_ProductCustomer UNIQUE(ProductId, CustomerId)
    );
END;
