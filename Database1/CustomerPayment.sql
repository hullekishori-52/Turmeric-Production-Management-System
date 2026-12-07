CREATE TABLE [dbo].[CustomerPayment]
(
	[CustomerPaymentId] INT IDENTITY(1,1)NOT NULL PRIMARY KEY, 
    [CustomerID] INT NULL, 
    [LeadgeId] INT NULL,
	 [TotalAmount] NVARCHAR(50) NULL, 
    [Date] DATETIME NULL,
	    [PaymentStatus]   VARCHAR (50)    NOT NULL CHECK ([PaymentStatus] IN ('Paid', 'Pending')),

	FOREIGN KEY ([CustomerID]) REFERENCES [Customer]([CustomerID]),
    FOREIGN KEY ([LeadgeId]) REFERENCES [CustomerLedgers]([LeadgeId])
);
