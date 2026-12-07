CREATE TABLE [dbo].[Production] (
    [ProductionID] INT       IDENTITY (201, 1)    NOT NULL,
    [ProductName]  VARCHAR (100) NULL,
    [StartDate]    DATETIME2 (7) NOT NULL,
    [EndDate]      DATETIME2 (7) NULL,
    [StatusID]     INT           NULL,
	    [price] DECIMAL(18,2) NULL,


    [Stock]        NVARCHAR(50)          NOT NULL,
 [WorkerID]   INT    NULL,
[RawMaterialID]   INT    NULL,

    [Quantity] DECIMAL(18, 2) NULL, 
    PRIMARY KEY CLUSTERED ([ProductionID] ASC),
    FOREIGN KEY ([StatusID]) REFERENCES [dbo].[StatusTable] ([StatusID]),
	    FOREIGN KEY ([WorkerID]) REFERENCES [dbo].[Worker] ([WorkerID]),
    FOREIGN KEY ([RawMaterialID]) REFERENCES [dbo].[RawMaterials] ([RawMaterialID])

);

