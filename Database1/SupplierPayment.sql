CREATE TABLE [dbo].[SupplierPayment]
(
	[SupplierpayID] INT IDENTITY(1,1)NOT NULL PRIMARY KEY, 
	[SupplierID] INT NULL,
    [InvoiceID] INT NULL, 
    [TotalAmount] DECIMAL(18, 2) NULL, 
    [Date] DATETIME NULL,
	    [PaymentStatus]   VARCHAR (50)    NOT NULL CHECK ([PaymentStatus] IN ('Paid', 'Pending')),

	 FOREIGN KEY ([InvoiceID]) REFERENCES [dbo].[SupplierInvoice] ([InvoiceID]),
	   FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Supplier] ([SupplierID])



)
