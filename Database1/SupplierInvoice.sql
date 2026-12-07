CREATE TABLE [dbo].[SupplierInvoice] (
    [InvoiceID] INT IDENTITY(1,1) PRIMARY KEY,
    [InvoiceNumber] VARCHAR(50) UNIQUE NOT NULL,
    [SupplierID] INT NOT NULL,
    [PurchaseOrderDetailID] INT NOT NULL,
    [InvoiceDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [TotalAmount] DECIMAL(18,2) NOT NULL,
    [PaidAmount] DECIMAL(18,2) NOT NULL,
    [PaymentStatus] VARCHAR(50) NOT NULL CHECK ([PaymentStatus] IN ('Paid', 'Pending')),
    FOREIGN KEY ([SupplierID]) REFERENCES [Supplier]([SupplierID]),
    FOREIGN KEY ([PurchaseOrderDetailID]) REFERENCES [PurchaseOrderDetails]([PurchaseOrderDetailID])
);



