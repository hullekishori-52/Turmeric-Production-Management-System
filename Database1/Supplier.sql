CREATE TABLE [dbo].[Supplier] (
    [SupplierID] INT       IDENTITY (701, 1)    NOT NULL,
    [FirstName]  VARCHAR (100) NOT NULL,
    [LastName]   VARCHAR (100) NOT NULL,
    [PhoneNo]    VARCHAR (10)  NULL,
    [Email]      VARCHAR (100) NULL,
    [Address]    TEXT          NULL,
    [AccountNo]  VARCHAR (100) NOT NULL,
    [IsActive] BIT NULL, 
    [RegDate] DATETIME NULL, 
    [RegTime] NVARCHAR(50) NULL, 
    PRIMARY KEY CLUSTERED ([SupplierID] ASC)
);