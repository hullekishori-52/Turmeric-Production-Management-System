CREATE TABLE [dbo].[Worker] (
    [WorkerID]  INT          IDENTITY (10001, 1)   NOT NULL,
    [WorkerName] VARCHAR (100)   NOT NULL,
    [PhoneNo]   VARCHAR (10)    NULL,
    [Email]     VARCHAR (100)   NULL,
    [Role]      TEXT            NULL,
	[Position] NVARCHAR(100)  NULL,
    [Department] NVARCHAR(100) NULL,
	[Qualification] NVARCHAR(200) NULL,
		[address] NVARCHAR(200) NULL,

    [HireDate]  DATETIME2 (7)   NOT NULL,
    [Salary]    DECIMAL (18, 2) NOT NULL,
    [AttendanceDate] DATETIME NULL, 
    [AttendanceStatus] NVARCHAR(50) NULL, 
    [Status] VARCHAR(20) NULL, 
    PRIMARY KEY CLUSTERED ([WorkerID] ASC)
);

