CREATE TABLE [dbo].[WorkerRoleAssignments] (
    [AssignmentID]     INT            IDENTITY (1, 1) NOT NULL,
    [WorkerID]       INT            NOT NULL,
    [RoleID]           INT            NOT NULL,
    [Responsibilities] NVARCHAR (MAX) NULL,
    [OrderID]          INT            NULL,
    [CustomerID]       INT            NOT NULL,
    [StartDate]        DATE           NOT NULL,
    [EndDate]          DATE           NOT NULL,
    PRIMARY KEY CLUSTERED ([AssignmentID] ASC),
	 FOREIGN KEY ([WorkerID]) REFERENCES [dbo].[Worker] ([WorkerID]),
	 FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Roles] ([RoleID]),
	 FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer] ([CustomerID]),
);

