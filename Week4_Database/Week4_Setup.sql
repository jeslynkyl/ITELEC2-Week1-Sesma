IF DB_ID('Week4AuditDb') IS NULL CREATE DATABASE Week4AuditDb;
GO
USE Week4AuditDb;
GO
IF OBJECT_ID('dbo.Students', 'U') IS NULL
CREATE TABLE dbo.Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Course    NVARCHAR(20)  NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 4)
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
INSERT INTO dbo.Students (FullName, Course, YearLevel) VALUES
    (N'Maria Santos', N'BSIT', 2),
    (N'Juan Dela Cruz', N'BSCS', 3);
GO

-- Main database: Product inventory for my CRUD app
IF DB_ID('Week4Db') IS NULL CREATE DATABASE Week4Db;
GO
USE Week4Db;
GO
IF OBJECT_ID('dbo.Products', 'U') IS NULL
CREATE TABLE dbo.Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100)  NOT NULL,
    Price     DECIMAL(10, 2) NOT NULL CHECK (Price >= 0),
    Stock     INT            NOT NULL CHECK (Stock >= 0)
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
INSERT INTO dbo.Products (Name, Price, Stock) VALUES
    (N'Laptop', 12000.00, 7),
    (N'Mouse', 250.00, 13),
    (N'Keyboard', 550.00, 15);
GO

-- Week 6: login accounts. Only a salt and a hash are stored, never a password.
USE Week4Db;
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserId   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    Salt     VARBINARY(16) NOT NULL,
    Hash     VARBINARY(32) NOT NULL
);
GO
