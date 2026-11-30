-- Apply manually to an empty sample database in SQL Server Management Studio.
-- Procedure signatures and result columns match the original DbSharp output.

CREATE TABLE [dbo].[Todo]
([TodoId] UniqueIdentifier NOT NULL
,[Title] Nvarchar(128) NOT NULL
,[CreateTime] DateTimeOffset(7) NOT NULL
,[Priority] Int NOT NULL
,[DueDate] Date NULL
,CONSTRAINT [Todo_PrimaryKey] PRIMARY KEY CLUSTERED ([TodoId])
)
GO

CREATE PROCEDURE [dbo].[Todo_Add_20250210]
(@TodoId UniqueIdentifier
,@Title Nvarchar(128)
,@CreateTime DateTimeOffset(7)
,@Priority Int
,@DueDate Date
) AS

INSERT [dbo].[Todo] (TodoId, Title, CreateTime, Priority, DueDate)
VALUES (@TodoId, @Title, @CreateTime, @Priority, @DueDate)
GO

CREATE PROCEDURE [dbo].[Todo_Edit_20250210]
(@TodoId UniqueIdentifier
,@Title Nvarchar(128)
,@Priority Int
,@DueDate Date
) AS

UPDATE [dbo].[Todo]
SET Title = @Title
,Priority = @Priority
,DueDate = @DueDate
WHERE TodoId = @TodoId
GO

CREATE PROCEDURE [dbo].[Todo_Delete_20250210]
(@TodoId UniqueIdentifier
) AS

DELETE [dbo].[Todo] WHERE TodoId = @TodoId
GO

CREATE PROCEDURE [dbo].[Todo_Get_20250210]
(@DueDateNotNull Bit
) AS

SELECT TodoId, Title, CreateTime, Priority, DueDate
FROM [dbo].[Todo]
WHERE @DueDateNotNull IS NULL
OR (@DueDateNotNull = 1 AND DueDate IS NOT NULL)
OR (@DueDateNotNull = 0 AND DueDate IS NULL)
ORDER BY CreateTime DESC, TodoId
GO

CREATE PROCEDURE [dbo].[Todo_Get_By_TodoId_20250210]
(@TodoId UniqueIdentifier
) AS

SELECT TodoId, Title, CreateTime, Priority, DueDate
FROM [dbo].[Todo]
WHERE TodoId = @TodoId
GO
