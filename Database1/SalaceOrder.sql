CREATE TABLE [dbo].[SalaceOrder]
(
	[OrderID] INT IDENTITY(1,1) PRIMARY KEY,
    [CustomerID] INT,
    [ProductionID] INT,
   [Quantity] INT NOT NULL CHECK([Quantity] > 0),
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [TotalPrice] AS ([Quantity] * [UnitPrice]) PERSISTED,
    [OrderDate] DATETIME DEFAULT GETDATE(),
	FOREIGN KEY ([CustomerID]) REFERENCES [Customer]([CustomerID]),
    FOREIGN KEY ([ProductionID]) REFERENCES [Production]([ProductionID])
)
