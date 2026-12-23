
# Employee Management System

A console-based Employee Management System built with C#, .NET 10, SQL Server, and ADO.NET.

The application evolved from JSON-based storage to a relational database with persistent employee records.

## Features

- Display all employees.
- Add developers and managers with duplicate ID validation.
- Search employees by ID or salary.
- Update employee salaries.
- Delete employees with confirmation.
- Display active employees.
- Find the highest-paid non-resigned employee.
- Automatically record salary changes in a history table.
- Validate user input and handle database errors.
- Interactive console menu.

## Technologies

- C#
- .NET 10
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- ADO.NET
- Microsoft.Data.SqlClient
- Humanizer
- Git & GitHub

## Application Architecture

- **Presentation Layer:** Interactive console menu in Program.cs.
- **Domain Models:** Employee, Developer, and Manager classes.
- **Business Logic:** Salary calculation, employee states, and validation.
- **Data Access Layer:** EmployeeRepository using ADO.NET.
- **Database Layer:** Relational tables, views, stored procedures, functions, triggers, and indexes.

## C# Concepts

- Object-Oriented Programming (OOP)
  - Encapsulation
  - Inheritance
  - Polymorphism
- Interfaces
- Extension Methods
- Collections
- LINQ
- Exception Handling
- Input Validation
- Nullable Reference Types
- Enumerations
- Repository Pattern
- Parameterized Database Commands

## SQL Server Concepts

- Primary Keys
- Foreign Keys
- Constraints
- INSERT, SELECT, UPDATE, and DELETE
- WHERE and ORDER BY
- DISTINCT, LIKE, and BETWEEN
- INNER JOIN and LEFT JOIN
- Aggregate Functions
- GROUP BY and HAVING
- Subqueries
- Views
- Stored Procedures
- User-Defined Functions
- Transactions
- COMMIT and ROLLBACK
- TRY/CATCH
- Triggers
- Indexes

## Database Structure

| Table | Description |
|---|---|
| Employees | Stores common employee information, salary, type, and state. |
| Developers | Stores programming language information for developers. |
| Managers | Stores team size information for managers. |
| SalaryHistory | Records previous salaries, new salaries, and change dates. |

The EmployeeDetails view combines employee records with their role-specific information.

## Database Integrity

- Primary and foreign key constraints.
- Validation of employee IDs, salaries, and employee states.
- Transaction-based employee insertion and deletion.
- Error handling using TRY/CATCH and ROLLBACK.
- Parameterized commands to reduce SQL injection risks.
- Automatic salary change auditing using triggers.
- Indexes on employee names, salaries, and salary history employee IDs.

## Project Structure

```text
Employee Management System/
├── EmployeeMnanagementSystem/
│   ├── Employee.cs
│   ├── Developer.cs
│   ├── Manager.cs
│   ├── EmployeeState.cs
│   ├── IEmployeeAction.cs
│   ├── EmployeeExtensions.cs
│   ├── EmployeeRepository.cs
│   └── Program.cs
│
├── SQL/
│   ├── EmployeeManagementDB.sql
│   ├── SampleData.sql
│   └── Queries.sql
│
├── Employee Management System.slnx
├── .gitignore
├── .gitattributes
└── README.md
```

## Getting Started

### Prerequisites

- Visual Studio with .NET 10 SDK.
- Microsoft SQL Server or SQL Server Express.
- SQL Server Management Studio (SSMS).

### Database Setup

On a fresh SQL Server installation:

1. Open SQL Server Management Studio.
2. Execute `SQL/EmployeeManagementDB.sql` to create the database and its objects.
3. Execute `SQL/SampleData.sql` once to insert sample employee records.
4. Optionally execute `SQL/Queries.sql` to explore the database and analytical queries.

Do not rerun the database setup script or sample inserts against an existing installation.

### Connection Configuration

The application uses ADO.NET with Microsoft.Data.SqlClient to connect to SQL Server.

The default connection targets the local SQLEXPRESS01 instance using Windows Authentication.

To use another SQL Server instance, configure the `EMPLOYEE_DB_CONNECTION` environment variable with an appropriate connection string.

Example using PowerShell:

```powershell
$env:EMPLOYEE_DB_CONNECTION = 'Server=.\SQLEXPRESS;Database=EmployeeManagementDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;'
```

Replace the server name with your own SQL Server instance name.

The certificate trust setting is intended for local development only. Production environments should use validated server certificates.

### Run the Application

1. Clone or download the repository.
2. Open `Employee Management System.slnx` using Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Run the application.
6. Select an operation from the console menu.

## Application Menu

```text
========== Employee Management System ==========

1. Display All Employees
2. Add Developer
3. Add Manager
4. Search Employee by ID
5. Update Employee Salary
6. Delete Employee
7. Display Active Employees
8. Find Highest Salary
9. Search Employees by Salary
0. Exit
```

## Testing

Core application functionality was manually tested, including:

- Database connectivity.
- Employee data retrieval.
- Developer and manager insertion.
- Employee search.
- Salary updates.
- Employee deletion.
- Console menu operations.
- Input validation and database error handling.

The organized SQL setup scripts are intended for fresh installations. A complete fresh-install test of the final scripts has not yet been performed.

## Project Purpose

This portfolio project demonstrates the integration of object-oriented C# programming with relational database design and practical database operations using ADO.NET.

The original JSON-based storage was replaced with SQL Server to demonstrate database persistence, transaction management, and application integration.

The project was developed to strengthen practical C# and SQL Server skills and demonstrate the ability to build a functional database-driven application.
