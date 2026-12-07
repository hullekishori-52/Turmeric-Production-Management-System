CREATE TABLE  [dbo].[RawMaterials](
    [RawMaterialID] INT IDENTITY(1,1) ,
    [MaterialName] NVARCHAR(255) NOT NULL,
    [CategoryID] INT NOT NULL,
    [SupplierID] INT NOT NULL,
    [Unit] NVARCHAR(50) NOT NULL,
    [UnitPrice] DECIMAL(10,2) NOT NULL,
    [Quantity] INT NOT NULL,
    Description NVARCHAR(MAX),
    [EnteredDate] DATE NOT NULL,
    [FinishedDate] DATE NULL,
    [Status] NVARCHAR(50) NOT NULL,
		[Stock] NVARCHAR(50) NULL, 
    PRIMARY KEY CLUSTERED ([RawMaterialID] ASC),
			FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[Category] ([CategoryID]),
	FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Supplier] ([SupplierID])
);
