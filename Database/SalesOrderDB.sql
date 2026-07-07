IF DB_ID('SalesOrderDB') IS NULL
BEGIN
    CREATE DATABASE SalesOrderDB;
END
GO

USE SalesOrderDB;
GO

IF OBJECT_ID('dbo.OrderDetails', 'U') IS NOT NULL DROP TABLE dbo.OrderDetails;
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Item', 'U') IS NOT NULL DROP TABLE dbo.Item;
IF OBJECT_ID('dbo.Client', 'U') IS NOT NULL DROP TABLE dbo.Client;
GO

CREATE TABLE dbo.Client (
    ClientId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CustomerName NVARCHAR(200) NOT NULL,
    Address NVARCHAR(300) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    Email NVARCHAR(150) NOT NULL
);
GO

CREATE TABLE dbo.Item (
    ItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ItemCode NVARCHAR(50) NOT NULL,
    Description NVARCHAR(250) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    CONSTRAINT UQ_Item_ItemCode UNIQUE (ItemCode)
);
GO

CREATE TABLE dbo.Orders (
    OrderId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ClientId INT NOT NULL,
    OrderDate DATETIME2 NOT NULL,
    SubTotal DECIMAL(18,2) NOT NULL,
    TaxTotal DECIMAL(18,2) NOT NULL,
    GrandTotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Orders_Client FOREIGN KEY (ClientId) REFERENCES dbo.Client (ClientId)
);
GO

CREATE TABLE dbo.OrderDetails (
    OrderDetailId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderId INT NOT NULL,
    ItemId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    TaxRate DECIMAL(18,2) NOT NULL,
    ExclAmount DECIMAL(18,2) NOT NULL,
    TaxAmount DECIMAL(18,2) NOT NULL,
    InclAmount DECIMAL(18,2) NOT NULL,
    Note NVARCHAR(500) NULL,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetails_Item FOREIGN KEY (ItemId) REFERENCES dbo.Item (ItemId)
);
GO

CREATE INDEX IX_Client_CustomerName ON dbo.Client (CustomerName);
CREATE INDEX IX_Item_Description ON dbo.Item (Description);
CREATE INDEX IX_Orders_OrderDate ON dbo.Orders (OrderDate);
CREATE INDEX IX_OrderDetails_OrderId ON dbo.OrderDetails (OrderId);
CREATE INDEX IX_OrderDetails_ItemId ON dbo.OrderDetails (ItemId);
GO

INSERT INTO dbo.Client (CustomerName, Address, City, Phone, Email) VALUES
('Acme Retail Ltd', '12 Market Street', 'London', '+44 20 1111 1001', 'contact@acmeretail.co.uk'),
('Northwind Traders', '77 Commerce Ave', 'Manchester', '+44 20 1111 1002', 'info@northwind.com'),
('BluePeak Supplies', '11 Industrial Road', 'Birmingham', '+44 20 1111 1003', 'sales@bluepeak.co.uk'),
('Contoso Wholesale', '900 Station Way', 'Leeds', '+44 20 1111 1004', 'orders@contoso.com'),
('Evergreen Distribution', '45 River Park', 'Liverpool', '+44 20 1111 1005', 'hello@evergreen.co.uk'),
('Summit Office Solutions', '88 Hill Street', 'Bristol', '+44 20 1111 1006', 'support@summitoffice.co.uk'),
('Pioneer Hardware', '22 Forge Lane', 'Glasgow', '+44 20 1111 1007', 'team@pioneerhardware.co.uk'),
('Vertex Imports', '19 Dockside', 'Cardiff', '+44 20 1111 1008', 'imports@vertex.co.uk'),
('PrimeTech Systems', '101 Innovation Park', 'Edinburgh', '+44 20 1111 1009', 'sales@primetech.co.uk'),
('Metro Provisions', '3 Central Square', 'Sheffield', '+44 20 1111 1010', 'orders@metroprovisions.co.uk');
GO

INSERT INTO dbo.Item (ItemCode, Description, Price) VALUES
('ITM-1001', 'Premium Office Chair', 189.00),
('ITM-1002', 'Ergonomic Desk', 299.00),
('ITM-1003', '27 Inch Monitor', 249.00),
('ITM-1004', 'Wireless Keyboard', 59.00),
('ITM-1005', 'Wireless Mouse', 39.00),
('ITM-1006', 'USB-C Docking Station', 129.00),
('ITM-1007', 'Laser Printer', 329.00),
('ITM-1008', 'A4 Paper Pack', 12.50),
('ITM-1009', 'Shredder', 149.00),
('ITM-1010', 'Conference Phone', 219.00),
('ITM-1011', 'Network Switch', 179.00),
('ITM-1012', 'Laptop Stand', 34.00),
('ITM-1013', 'Filofax Binder', 26.00),
('ITM-1014', 'Smart HDMI Cable', 18.00),
('ITM-1015', 'Stationery Set', 22.00),
('ITM-1016', 'Presentation Remote', 45.00),
('ITM-1017', 'Label Printer', 139.00),
('ITM-1018', 'Desk Lamp', 49.00),
('ITM-1019', 'Filing Cabinet', 199.00),
('ITM-1020', 'Access Point', 159.00);
GO
