CREATE TABLE dbo.Users
(
 UserId INT IDENTITY(1,1) NOT NULL,
 FullName NVARCHAR(100) NOT NULL,
 Username NVARCHAR(50) NOT NULL,
 PasswordHash NVARCHAR(64) NOT NULL,
 Email NVARCHAR(100) NOT NULL,
 Phone NVARCHAR(20) NULL,
 Role NVARCHAR(20) NOT NULL,
 Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Status DEFAULT ('Active'),
 CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
 CONSTRAINT PK_Users PRIMARY KEY (UserId),
 CONSTRAINT UQ_Users_Username UNIQUE (Username),
 CONSTRAINT UQ_Users_Email UNIQUE (Email),
 CONSTRAINT CK_Users_Role CHECK (Role IN ('SuperAdmin', 'ShopOwner', 'Customer')),
 CONSTRAINT CK_Users_Status CHECK (Status IN ('Active', 'Pending', 'Suspended'))
);

-- 2. Shops : every ShopOwner owns exactly one shop -------------------------
CREATE TABLE dbo.Shops
(
 ShopId INT IDENTITY(1,1) NOT NULL,
 OwnerId INT NOT NULL,
 ShopName NVARCHAR(100) NOT NULL,
 Location NVARCHAR(100) NOT NULL,
 CONSTRAINT PK_Shops PRIMARY KEY (ShopId),
 CONSTRAINT UQ_Shops_Owner UNIQUE (OwnerId),
 CONSTRAINT FK_Shops_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(UserId)
);

DECLARE @h NVARCHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';
INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status) VALUES
('Platform Owner', 'admin', @h, 'admin@shopease.com', '01700000000', 'SuperAdmin', 'Active'),
('Karim Uddin', 'karim', @h, 'karim@techzone.com', '01711111111', 'ShopOwner', 'Active'),
('Nasrin Akter', 'nasrin', @h, 'nasrin@bookhouse.com', '01722222222', 'ShopOwner', 'Active'),
('Rafi Ahmed', 'rafi', @h, 'rafi@gmail.com', '01811111111', 'Customer', 'Active'),
('Sadia Islam', 'sadia', @h, 'sadia@gmail.com', '01822222222', 'Customer', 'Active'),
('Tanvir Hasan', 'tanvir', @h, 'tanvir@fashionbd.com', '01733333333', 'ShopOwner', 'Pending');
INSERT INTO dbo.Shops (OwnerId, ShopName, Location) VALUES
(2, 'TechZone', 'Dhaka'),
(3, 'BookHouse', 'Chattogram'), (6, 'FashionBD', 'Dhaka');
