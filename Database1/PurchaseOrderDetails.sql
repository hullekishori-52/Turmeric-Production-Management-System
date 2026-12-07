CREATE TABLE [dbo].[PurchaseOrderDetails]
(
	 [PurchaseOrderDetailID] INT IDENTITY(1,1) PRIMARY KEY,
    [PurchaseOrderID] INT NOT NULL,
    [RawMaterialID] INT NOT NULL,
	[SupplierID] INT,
    [Quantity] INT NOT NULL CHECK(Quantity > 0),
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [TotalPrice] AS ([Quantity] * [UnitPrice]) PERSISTED,
    FOREIGN KEY ([PurchaseOrderID]) REFERENCES [PurchaseOrders]([PurchaseOrderID]),
    FOREIGN KEY ([RawMaterialID]) REFERENCES [RawMaterials]([RawMaterialID]),
	    FOREIGN KEY ([SupplierID]) REFERENCES [Supplier]([SupplierID])

);