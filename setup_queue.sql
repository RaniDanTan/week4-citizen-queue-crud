IF DB_ID('Week4_CitizenQueue_Test') IS NULL
    CREATE DATABASE Week4_CitizenQueue_Test;
GO

USE Week4_CitizenQueue_Test;
GO

IF OBJECT_ID('dbo.QueueItems', 'U') IS NOT NULL
    DROP TABLE dbo.QueueItems;
GO

CREATE TABLE dbo.QueueItems (
    QueueId INT IDENTITY(1,1) PRIMARY KEY,
    CitizenName NVARCHAR(100) NOT NULL,
    ServiceType NVARCHAR(50) NOT NULL,
    PriorityLevel INT NOT NULL CHECK (PriorityLevel BETWEEN 1 AND 4)
);
GO

INSERT INTO dbo.QueueItems (CitizenName, ServiceType, PriorityLevel)
VALUES
    (N'Liam O''Brien', N'Civil Registry', 2),
    (N'Sofia Reyes', N'Business Permit', 1),
    (N'Marco Santos', N'Clearance', 4);
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        PasswordHash VARBINARY(32) NOT NULL
    );
END