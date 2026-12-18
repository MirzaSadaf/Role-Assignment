SET XACT_ABORT ON;
IF OBJECT_ID('dbo.Products') IS NOT NULL RETURN;
BEGIN TRANSACTION;
DECLARE @tech int=(SELECT ShopId FROM Shops WHERE ShopName='TechZone'),
        @books int=(SELECT ShopId FROM Shops WHERE ShopName='BookHouse');
CREATE TABLE dbo.Categories
 (
     CategoryId   INT          IDENTITY(1,1) NOT NULL,
     CategoryName NVARCHAR(50) NOT NULL,
      CONSTRAINT PK_Categories      PRIMARY KEY (CategoryId),
      CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName)
 );
 -- 4. Products : belong to one shop and one category -------------------------
 CREATE TABLE dbo.Products
 (
     ProductId   INT            IDENTITY(1,1) NOT NULL,
     ShopId      INT            NOT NULL,
     CategoryId INT             NOT NULL,
     ProductName NVARCHAR(100) NOT NULL,
     Brand       NVARCHAR(50)   NULL,
     Price       DECIMAL(10,2) NOT NULL,
     Stock       INT            NOT NULL,
     MinStock    INT            NOT NULL CONSTRAINT DF_Products_MinStock DEFAULT (5),
     AddedOn     DATE           NOT NULL CONSTRAINT DF_Products_AddedOn DEFAULT (GETDATE()),
      CONSTRAINT PK_Products            PRIMARY KEY (ProductId),
      CONSTRAINT FK_Products_Shops      FOREIGN KEY (ShopId)     REFERENCES dbo.Shops(ShopId),
      CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
      CONSTRAINT CK_Products_Price      CHECK (Price >= 0),
      CONSTRAINT CK_Products_Stock      CHECK (Stock >= 0 AND MinStock >= 0)
 );
 -- 5. Orders and OrderItems : one order has many items ---------------------------
 CREATE TABLE dbo.Orders
 (
     OrderId     INT           IDENTITY(1001,1) NOT NULL,
     CustomerId INT            NOT NULL,
     OrderDate   DATETIME      NOT NULL CONSTRAINT DF_Orders_Date DEFAULT (GETDATE()),
     TotalAmount DECIMAL(12,2) NOT NULL,
      CONSTRAINT PK_Orders       PRIMARY KEY (OrderId),
      CONSTRAINT FK_Orders_Users FOREIGN KEY (CustomerId) REFERENCES dbo.Users(UserId)
 );
 CREATE TABLE dbo.OrderItems
 (
     OrderItemId INT           IDENTITY(1,1) NOT NULL,
     OrderId     INT           NOT NULL,
     ProductId   INT           NOT NULL,
     Quantity    INT           NOT NULL,
     UnitPrice   DECIMAL(10,2) NOT NULL,
      CONSTRAINT PK_OrderItems          PRIMARY KEY (OrderItemId),
      CONSTRAINT FK_OrderItems_Orders   FOREIGN KEY (OrderId)   REFERENCES dbo.Orders(OrderId),
      CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
      CONSTRAINT CK_OrderItems_Qty      CHECK (Quantity > 0)
);
 INSERT INTO dbo.Categories (CategoryName) VALUES
  ('Electronics'), ('Books'), ('Accessories'), ('Stationery');
 INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Brand, Price, Stock, MinStock) VALUES
  (@tech, 1, 'Wireless Mouse',          'Logitech', 1250.00, 40, 10),
  (@tech, 1, 'Mechanical Keyboard',     'Redragon', 4500.00, 8, 10),
  (@tech, 1, 'USB-C Charger 65W',       'Anker',    3200.00, 25, 5),
  (@tech, 3, 'Laptop Sleeve 15"',       'Generic',   850.00, 3, 5),
  (@tech, 1, 'Bluetooth Speaker',       'JBL',      6800.00, 12, 4),
  (@books, 2, 'C# 12 in a Nutshell',     'O''Reilly',3950.00, 15, 3),
  (@books, 2, 'Clean Code',              'Pearson', 2600.00, 0, 3),
  (@books, 4, 'A4 Notebook (Pack of 5)', 'Matador',   450.00, 60, 20),
  (@books, 2, 'Head First Design Patterns', 'O''Reilly', 3400.00, 6, 3),
  (@books, 4, 'Gel Pen Set',             'Matador',   180.00, 4, 10);
COMMIT;