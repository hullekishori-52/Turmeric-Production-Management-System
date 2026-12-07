CREATE TABLE [dbo].[Roles]
(
	[RoleID] INT IDENTITY(1,1)NOT NULL PRIMARY KEY, 
    [Role] NVARCHAR(50) NULL, 
    [Responsibilities] NVARCHAR(300) NULL
)
