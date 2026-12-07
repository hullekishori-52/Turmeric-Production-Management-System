CREATE TABLE [dbo].[VehicleDetails] (
    [VehicleID]      INT    IDENTITY (901, 1)       NOT NULL,
    [VehicleName]    VARCHAR (100) NULL,
    [RegistrationNo] VARCHAR (100) NULL,
    [InsurranceNo]   VARCHAR (100) NULL,
    [Capacity]       VARCHAR (100) NULL,
    [Status]         TEXT          NULL,
    [Lincense] VARCHAR(50) NULL, 
    [OwnerName] VARCHAR(50) NULL, 
    [MobileNo] NVARCHAR(50) NULL, 
    PRIMARY KEY CLUSTERED ([VehicleID] ASC)
);

