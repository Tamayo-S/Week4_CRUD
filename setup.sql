
CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(20) NOT NULL,
    YearLevel INT NOT NULL,
    CONSTRAINT CK_YearLevel
        CHECK (YearLevel BETWEEN 1 AND 4)
);
GO

-- Insert fictional student records
INSERT INTO Students (FullName, Course, YearLevel)
VALUES
    ('Alex Santos', 'BSIT', 1),
    ('Jamie Cruz', 'BSIT', 2),
    ('Sam Reyes', 'BSIT', 3);

-- Display all student records
SELECT * FROM Students;

GO

USE StudentDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;
GO
