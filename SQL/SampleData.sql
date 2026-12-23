-- Sample data: run once after EmployeeManagementDB.sql on a fresh database.
USE EmployeeManagementDB;
GO

-- Developer and manager examples
EXEC dbo.AddDeveloper
    @EmployeeID = 1, @Name = 'Zeyad',
    @Salary = 1000, @ProgrammingLanguage = 'C#';

EXEC dbo.AddManager
    @EmployeeID = 2, @Name = 'Ahmad',
    @Salary = 2500, @TeamSize = 5;

EXEC dbo.AddDeveloper
    @EmployeeID = 3, @Name = 'Omar',
    @Salary = 1800, @ProgrammingLanguage = 'Python';

EXEC dbo.AddManager
    @EmployeeID = 4, @Name = 'Khaled',
    @Salary = 3500, @TeamSize = 10;
GO

EXEC dbo.GetAllEmployees;
