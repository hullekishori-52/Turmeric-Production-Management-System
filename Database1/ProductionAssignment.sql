CREATE TABLE [dbo].[ProductionAssignment] (
    [AssignmentID]    INT     IDENTITY (301, 1)      NOT NULL,
    [ProductionID]    INT           NULL,
    [WorkerID]        INT           NULL,
    [TaskDescription] TEXT          NOT NULL,
    [AssignmentDate]  DATETIME2 (7) NOT NULL,
    [CompletionDate]  DATETIME2 (7) NULL,
    PRIMARY KEY CLUSTERED ([AssignmentID] ASC),
    FOREIGN KEY ([ProductionID]) REFERENCES [dbo].[Production] ([ProductionID]),
    FOREIGN KEY ([WorkerID]) REFERENCES [dbo].[Worker] ([WorkerID])

);

