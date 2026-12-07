CREATE TABLE [dbo].[ProductionWaste] (
    [WasteID]       INT IDENTITY(1,1) PRIMARY KEY,
    [ProductionID]  INT NOT NULL,
    [WasteType]     NVARCHAR(100) NOT NULL,
    [WasteQuantity] DECIMAL(10,2) NOT NULL,
    [WasteDate]     DATE NOT NULL,
    [Notes]         NVARCHAR(MAX) NULL,
		 FOREIGN KEY ([ProductionID]) REFERENCES [dbo].[Production] ([ProductionID]),

);
