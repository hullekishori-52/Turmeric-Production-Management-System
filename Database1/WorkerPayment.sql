CREATE TABLE [dbo].[WorkerPayment]
(
[PaymentID]       INT       IDENTITY (1,1) NOT NULL,
    [WorkerID]        INT             NOT NULL,
    [SalaryAmount]    DECIMAL (18,2)  NOT NULL,
    [PaymentDate]     DATETIME        NULL,
    [PaymentStatus]   VARCHAR (50)    NOT NULL CHECK ([PaymentStatus] IN ('Paid', 'Pending')),
    PRIMARY KEY CLUSTERED ([PaymentID] ASC),
    FOREIGN KEY ([WorkerID]) REFERENCES [dbo].[Worker] ([WorkerID])
	);
