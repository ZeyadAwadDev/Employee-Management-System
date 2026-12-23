-- Employee Management System
-- Database setup: run once on a fresh SQL Server database.
-- Do not run over an existing installation.

CREATE DATABASE EmployeeManagementDB;
GO
USE EmployeeManagementDB;
GO

-- Tables and relationships
CREATE TABLE dbo.Employees (
    EmployeeID INT PRIMARY KEY CHECK (EmployeeID > 0),
    Name NVARCHAR(100) NOT NULL,
    Salary DECIMAL(10,2) NOT NULL CHECK (Salary > 0),
    EmployeeState TINYINT NOT NULL CHECK (EmployeeState IN (0,1,2)),
    EmployeeType VARCHAR(20) NOT NULL
);

CREATE TABLE dbo.Developers (
    EmployeeID INT PRIMARY KEY,
    ProgrammingLanguage NVARCHAR(50) NOT NULL,
    FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID)
);

CREATE TABLE dbo.Managers (
    EmployeeID INT PRIMARY KEY,
    TeamSize INT NOT NULL CHECK (TeamSize > 0),
    FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID)
);

-- Keep salary history even if an employee is deleted.
CREATE TABLE dbo.SalaryHistory (
    HistoryID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    OldSalary DECIMAL(10,2) NOT NULL,
    NewSalary DECIMAL(10,2) NOT NULL,
    ChangeDate DATETIME2 DEFAULT SYSDATETIME()
);
GO

-- Employee details view
CREATE VIEW dbo.EmployeeDetails AS
SELECT e.EmployeeID, e.Name, e.Salary, e.EmployeeState,
       e.EmployeeType, d.ProgrammingLanguage, m.TeamSize
FROM dbo.Employees e
LEFT JOIN dbo.Developers d ON e.EmployeeID = d.EmployeeID
LEFT JOIN dbo.Managers m ON e.EmployeeID = m.EmployeeID;
GO

-- Read employees
CREATE PROCEDURE dbo.GetAllEmployees
AS
BEGIN
    SELECT * FROM dbo.EmployeeDetails;
END;
GO

CREATE PROCEDURE dbo.GetEmployeeById
    @EmployeeID INT
AS
BEGIN
    SELECT * FROM dbo.EmployeeDetails
    WHERE EmployeeID = @EmployeeID;
END;
GO

-- Update employee salary
CREATE PROCEDURE dbo.UpdateEmployeeSalary
    @EmployeeID INT,
    @NewSalary DECIMAL(10,2)
AS
BEGIN
    UPDATE dbo.Employees
    SET Salary = @NewSalary
    WHERE EmployeeID = @EmployeeID;
END;
GO

-- Add developer
CREATE PROCEDURE dbo.AddDeveloper
    @EmployeeID INT,
    @Name NVARCHAR(100),
    @Salary DECIMAL(10,2),
    @ProgrammingLanguage NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Employees
            (EmployeeID, Name, Salary, EmployeeState, EmployeeType)
        VALUES (@EmployeeID, @Name, @Salary, 0, 'Developer');

        INSERT INTO dbo.Developers (EmployeeID, ProgrammingLanguage)
        VALUES (@EmployeeID, @ProgrammingLanguage);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        THROW;
    END CATCH;
END;
GO

-- Add manager
CREATE PROCEDURE dbo.AddManager
    @EmployeeID INT,
    @Name NVARCHAR(100),
    @Salary DECIMAL(10,2),
    @TeamSize INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Employees
            (EmployeeID, Name, Salary, EmployeeState, EmployeeType)
        VALUES (@EmployeeID, @Name, @Salary, 0, 'Manager');

        INSERT INTO dbo.Managers (EmployeeID, TeamSize)
        VALUES (@EmployeeID, @TeamSize);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        THROW;
    END CATCH;
END;
GO

-- Delete employee and related details
CREATE PROCEDURE dbo.DeleteEmployee
    @EmployeeID INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.Developers WHERE EmployeeID = @EmployeeID;
        DELETE FROM dbo.Managers WHERE EmployeeID = @EmployeeID;
        DELETE FROM dbo.Employees WHERE EmployeeID = @EmployeeID;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        THROW;
    END CATCH;
END;
GO

-- Annual salary function
CREATE FUNCTION dbo.GetAnnualSalary(@Salary DECIMAL(10,2))
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN @Salary * 12;
END;
GO

-- Automatically record salary changes
CREATE TRIGGER dbo.trg_SalaryChange
ON dbo.Employees
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SalaryHistory (EmployeeID, OldSalary, NewSalary)
    SELECT i.EmployeeID, d.Salary, i.Salary
    FROM inserted i
    INNER JOIN deleted d ON i.EmployeeID = d.EmployeeID
    WHERE i.Salary <> d.Salary;
END;
GO

-- Indexes
CREATE INDEX IX_Employees_Name ON dbo.Employees(Name);
CREATE INDEX IX_Employees_Salary ON dbo.Employees(Salary);
CREATE INDEX IX_SalaryHistory_EmployeeID ON dbo.SalaryHistory(EmployeeID);
GO
