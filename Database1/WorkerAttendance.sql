CREATE TABLE [dbo].[WorkerAttendance]
(
	 [AttendanceID] INT PRIMARY KEY IDENTITY(1,1),
    [WorkerID] INT FOREIGN KEY REFERENCES [Worker]([WorkerID]) NOT NULL,
    [AttendanceDate] DATE NOT NULL,
    [CheckInTime] TIME,
    [CheckOutTime] TIME,
    [Status] VARCHAR(20) NOT NULL, -- Present, Absent, Late, Leave
    [Shift] VARCHAR(20),
    [OvertimeHours] DECIMAL(5,2),
    [Remarks] TEXT
)
