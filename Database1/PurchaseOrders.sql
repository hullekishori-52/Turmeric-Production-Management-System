CREATE TABLE [dbo].[PurchaseOrders]
(
[PurchaseOrderID] INT IDENTITY(1,1) PRIMARY KEY,
    [SupplierID] INT NOT NULL,
    [OrderDate] DATETIME DEFAULT GETDATE(),
    [TotalAmount] DECIMAL(18,2),
    FOREIGN KEY ([SupplierID]) REFERENCES [Supplier]([SupplierID])
	);
