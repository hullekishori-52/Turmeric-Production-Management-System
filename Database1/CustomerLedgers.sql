CREATE TABLE [dbo].[CustomerLedgers]
(
	[LeadgeId] INT IDENTITY(1,1) NOT NULL , 
    [Date] DATETIME NULL, 
	[Time] NVARCHAR(50) NULL, 
    [CustomerID] INT NOT NULL, 
    [Title] NVARCHAR(50) NULL, 
    [Debit] DECIMAL(18, 2) NULL, 
    [Credit] DECIMAL(18, 2) NULL, 
    [Notes] NVARCHAR(200) NULL, 
    [CreatedDate] DATETIME NULL,
	[ProductionID] int NULL,
	
	PRIMARY KEY CLUSTERED ([LeadgeId] ASC),
 FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer] ([CustomerID]),
  FOREIGN KEY ([ProductionID]) REFERENCES [dbo].[Production] ([ProductionID]),
 

);
