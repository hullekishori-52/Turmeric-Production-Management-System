CREATE TABLE [dbo].[VehicalCost] (
    [TransportID] INT IDENTITY(1,1),
    [VehicleID] INT NULL ,
    [ProductionID] INT NULL ,
    [CustomerID] INT NULL ,
    [SupplierID] INT NULL ,
	[City] NVARCHAR(100) NULL,
    [Distance] DECIMAL(10,2) NOT NULL,
    [CostPerKm] DECIMAL(10,2) NOT NULL,
    [TotalCost] AS (Distance * CostPerKm) PERSISTED,
	    PRIMARY KEY CLUSTERED ([TransportID] ASC),

	    FOREIGN KEY ([VehicleID]) REFERENCES [dbo].[VehicleDetails] ([VehicleID]),
    FOREIGN KEY ([ProductionID]) REFERENCES [dbo].[Production] ([ProductionID]),
	    FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Supplier] ([SupplierID]),
			    FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer] ([CustomerID])

);