CREATE TABLE [dbo].[Invoice] (
    [InvoiceID] INT IDENTITY(1,1) PRIMARY KEY,
    [CustomerID] INT NOT NULL,
    [ProductionID] INT NOT NULL,
    [CustomerPaymentId] INT NULL,
    [TransportID] INT NULL,
    [InvoiceDate] DATETIME DEFAULT GETDATE(),
    [TotalAmount] DECIMAL(18,2) NOT NULL,
    [GST] DECIMAL(10,2) NULL,
    [Discount] DECIMAL(10,2) NULL,
    [GrandTotal] AS (TotalAmount + (TotalAmount * GST / 100) - (TotalAmount * Discount / 100)) PERSISTED,
    [PaymentStatus] VARCHAR(50) NOT NULL CHECK ([PaymentStatus] IN ('Paid', 'Pending')),

    FOREIGN KEY ([CustomerID]) REFERENCES [Customer]([CustomerID]),
    FOREIGN KEY ([ProductionID]) REFERENCES [Production]([ProductionID]),
    FOREIGN KEY ([CustomerPaymentId]) REFERENCES [CustomerPayment]([CustomerPaymentId]),
    FOREIGN KEY ([TransportID]) REFERENCES [VehicalCost]([TransportID])
);
