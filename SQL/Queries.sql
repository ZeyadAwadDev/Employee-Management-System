-- Read-only queries and optional transaction examples.
-- Run after database setup and sample data.
USE EmployeeManagementDB;
GO

-- Display data
SELECT * FROM dbo.Employees;
SELECT * FROM dbo.Developers;
SELECT * FROM dbo.Managers;

-- Filtering and sorting
SELECT * FROM dbo.Employees WHERE EmployeeState = 0;
SELECT * FROM dbo.Employees WHERE Salary >= 1000 ORDER BY Salary DESC;
SELECT * FROM dbo.Employees WHERE EmployeeType = 'Developer';
SELECT DISTINCT EmployeeType FROM dbo.Employees;
SELECT * FROM dbo.Employees WHERE Name LIKE 'Z%';
SELECT * FROM dbo.Employees WHERE Salary BETWEEN 1000 AND 3000;

-- Aggregate functions
SELECT COUNT(*) AS TotalEmployees FROM dbo.Employees;
SELECT SUM(Salary) AS TotalSalaries FROM dbo.Employees;
SELECT AVG(Salary) AS AverageSalary FROM dbo.Employees;
SELECT MAX(Salary) AS HighestSalary, MIN(Salary) AS LowestSalary
FROM dbo.Employees;

-- GROUP BY and HAVING
SELECT EmployeeType, COUNT(*) AS TotalEmployees
FROM dbo.Employees GROUP BY EmployeeType;

SELECT EmployeeType, AVG(Salary) AS AverageSalary
FROM dbo.Employees GROUP BY EmployeeType;

SELECT EmployeeType, AVG(Salary) AS AverageSalary
FROM dbo.Employees GROUP BY EmployeeType
HAVING AVG(Salary) > 1500;

-- Subqueries
SELECT * FROM dbo.Employees
WHERE Salary > (SELECT AVG(Salary) FROM dbo.Employees);

SELECT * FROM dbo.Employees
WHERE Salary = (SELECT MAX(Salary) FROM dbo.Employees);

-- Joins
SELECT e.Name, e.Salary, d.ProgrammingLanguage
FROM dbo.Employees e
INNER JOIN dbo.Developers d ON e.EmployeeID = d.EmployeeID;

SELECT e.EmployeeID, e.Name, e.Salary, e.EmployeeState,
       e.EmployeeType, d.ProgrammingLanguage, m.TeamSize
FROM dbo.Employees e
LEFT JOIN dbo.Developers d ON e.EmployeeID = d.EmployeeID
LEFT JOIN dbo.Managers m ON e.EmployeeID = m.EmployeeID;

-- View and read procedures
SELECT * FROM dbo.EmployeeDetails;
EXEC dbo.GetAllEmployees;
EXEC dbo.GetEmployeeById @EmployeeID = 1;

-- Function and salary history
SELECT Name, Salary, dbo.GetAnnualSalary(Salary) AS AnnualSalary
FROM dbo.Employees;
SELECT * FROM dbo.SalaryHistory;

-- Optional salary update and trigger demonstration.
-- Run separately on sample data only. This permanently changes the salary.
/*
EXEC dbo.UpdateEmployeeSalary @EmployeeID = 1, @NewSalary = 1500;
EXEC dbo.UpdateEmployeeSalary @EmployeeID = 1, @NewSalary = 2000;
SELECT * FROM dbo.SalaryHistory;
*/

-- Optional delete and rollback demonstration.
-- Run separately on sample data only, without another open transaction.
/*
BEGIN TRY
    BEGIN TRANSACTION;

    EXEC dbo.DeleteEmployee @EmployeeID = 4;
    EXEC dbo.GetAllEmployees;

    IF @@TRANCOUNT > 0
        ROLLBACK;

    EXEC dbo.GetAllEmployees;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;

    THROW;
END CATCH;
*/
