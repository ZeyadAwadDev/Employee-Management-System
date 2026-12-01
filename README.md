# Employee Management System

A Console-Based Employee Management System built using C# and .NET 10 as a practical project to apply Object-Oriented Programming concepts and core C# features.

## Project Overview

This project provides a simple system for managing employees. It supports adding, searching, updating, displaying, and deleting employee records, with JSON file storage to preserve employee data between application runs.

The project was developed to practice and demonstrate practical C# programming skills.

## Features

- Display all employees.
- Add new employees with duplicate ID validation.
- Find employees by ID.
- Update employee salaries.
- Search for employees by salary.
- Display active employees.
- Find the highest-paid employee (excluding resigned employees).
- Delete employees.
- Save and load employee data using JSON serialization.

## Technologies & Concepts

- **C#**
- **.NET 10**
- **Object-Oriented Programming (OOP)**
  - Encapsulation
  - Inheritance
  - Polymorphism
  - Abstraction
- Interfaces
- Collections: `List<T>` and `Dictionary<TKey, TValue>`
- LINQ
- Extension Methods
- Generics
- `IEnumerable<T>` and `yield return`
- Exception Handling
- Nullable Reference Types
- JSON Serialization and Deserialization
- File Handling
- NuGet Packages: Humanizer

## Project Structure

```text
Employee Management System/
│
├── EmployeeMnanagementSystem/
│   ├── Developer.cs
│   ├── Employee.cs
│   ├── EmployeeExtensions.cs
│   ├── EmployeeState.cs
│   ├── IEmployeeAction.cs
│   ├── Manager.cs
│   ├── Program.cs
│   └── Employee Management System.csproj
│
├── .gitignore
├── .gitattributes
├── Employee Management System.slnx
└── README.md
```

## Data Persistence

Employee records are stored in a JSON file named `employees.json`.

The application loads employee data when it starts and saves changes whenever employee records are modified.

## How to Run

1. Clone or download this repository.
2. Open `Employee Management System.slnx` using Visual Studio.
3. Build the solution.
4. Run the project.

## Purpose

This project is part of my journey in learning C# and .NET. It demonstrates my ability to apply fundamental and intermediate programming concepts in a practical application.