CREATE TABLE [dbo].[Customer] (
    [CustomerID]  INT      IDENTITY (3001, 1)     NOT NULL,
    [CustomerName]  NVARCHAR(50) NOT NULL,
    [PhoneNo]     NVARCHAR(50)  NULL,
    [Email]       NVARCHAR(50) NULL,
    [IsActive] BIT NULL, 
    [Address]     NVARCHAR(150) NULL,
    [RegDate] DATETIME NULL, 
    [RegTime] NVARCHAR(50) NULL, 
    PRIMARY KEY CLUSTERED ([CustomerID] ASC)
);

