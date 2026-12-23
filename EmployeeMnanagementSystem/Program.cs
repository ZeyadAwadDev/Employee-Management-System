using Microsoft.Data.SqlClient;

namespace Employee_Managment_System
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            EmployeeRepository repository = new EmployeeRepository();

            while (true)
            {
                Console.WriteLine("\n========== Employee Management System ==========");
                Console.WriteLine("1. Display All Employees");
                Console.WriteLine("2. Add Developer");
                Console.WriteLine("3. Add Manager");
                Console.WriteLine("4. Search Employee by ID");
                Console.WriteLine("5. Update Employee Salary");
                Console.WriteLine("6. Delete Employee");
                Console.WriteLine("7. Display Active Employees");
                Console.WriteLine("8. Find Highest Salary");
                Console.WriteLine("9. Search Employees by Salary");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayEmployees(repository.GetAllEmployees());
                            break;

                        case "2":
                            AddDeveloper(repository);
                            break;

                        case "3":
                            AddManager(repository);
                            break;

                        case "4":
                            SearchEmployee(repository);
                            break;

                        case "5":
                            UpdateSalary(repository);
                            break;

                        case "6":
                            DeleteEmployee(repository);
                            break;

                        case "7":
                            DisplayEmployees(repository.GetAllEmployees()
                                .Where(e => e.state == EmployeeState.Active));
                            break;

                        case "8":
                            Employee? highest = repository.GetAllEmployees()
                                .Where(e => e.state != EmployeeState.Resigned)
                                .OrderByDescending(e => e.salary)
                                .FirstOrDefault();

                            if (highest != null)
                                highest.PrintEmployeeInfo();
                            else
                                Console.WriteLine("No employees found.");

                            break;

                        case "9":
                            decimal salary = ReadSalary("Enter salary: ");

                            DisplayEmployees(repository.GetAllEmployees()
                                .Where(e => e.salary == salary));
                            break;

                        case "0":
                        case null:
                            Console.WriteLine("Goodbye!");
                            return;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Database error: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Invalid input: {ex.Message}");
                }
            }
        }

        static void DisplayEmployees(IEnumerable<Employee> employees)
        {
            if (!employees.Any())
            {
                Console.WriteLine("No employees found.");
                return;
            }

            foreach (Employee employee in employees)
            {
                employee.PrintEmployeeInfo();
                Console.WriteLine("-------------------------");
            }
        }

        static void AddDeveloper(EmployeeRepository repository)
        {
            int id = ReadPositiveInt("Enter employee ID: ");

            if (repository.GetEmployeeById(id) != null)
            {
                Console.WriteLine("Employee already exists.");
                return;
            }

            string name = ReadText("Enter name: ", 100);
            decimal salary = ReadSalary("Enter salary: ");
            string language = ReadText("Enter programming language: ", 50);

            Developer developer = new Developer(id, name, salary, language);

            repository.AddEmployee(developer);

            Console.WriteLine("Developer added successfully!");
        }

        static void AddManager(EmployeeRepository repository)
        {
            int id = ReadPositiveInt("Enter employee ID: ");

            if (repository.GetEmployeeById(id) != null)
            {
                Console.WriteLine("Employee already exists.");
                return;
            }

            string name = ReadText("Enter name: ", 100);
            decimal salary = ReadSalary("Enter salary: ");
            int teamSize = ReadPositiveInt("Enter team size: ");

            Manager manager = new Manager(id, name, salary, teamSize);

            repository.AddEmployee(manager);

            Console.WriteLine("Manager added successfully!");
        }

        static void SearchEmployee(EmployeeRepository repository)
        {
            int id = ReadPositiveInt("Enter employee ID: ");

            Employee? employee = repository.GetEmployeeById(id);

            if (employee != null)
                employee.PrintEmployeeInfo();
            else
                Console.WriteLine("Employee not found.");
        }

        static void UpdateSalary(EmployeeRepository repository)
        {
            int id = ReadPositiveInt("Enter employee ID: ");

            if (repository.GetEmployeeById(id) == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            decimal salary = ReadSalary("Enter new salary: ");

            repository.UpdateEmployeeSalary(id, salary);

            Console.WriteLine("Salary updated successfully!");
        }

        static void DeleteEmployee(EmployeeRepository repository)
        {
            int id = ReadPositiveInt("Enter employee ID: ");

            Employee? employee = repository.GetEmployeeById(id);

            if (employee == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            employee.PrintEmployeeInfo();

            Console.Write("Confirm deletion (y/n): ");

            if (string.Equals(Console.ReadLine(), "y",
                StringComparison.OrdinalIgnoreCase))
            {
                repository.DeleteEmployee(id);

                Console.WriteLine("Employee deleted successfully!");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        static int ReadPositiveInt(string message)
        {
            Console.Write(message);

            if (!int.TryParse(Console.ReadLine(), out int value) || value <= 0)
                throw new ArgumentException("Enter a positive integer.");

            return value;
        }

        static decimal ReadSalary(string message)
        {
            Console.Write(message);

            if (!decimal.TryParse(Console.ReadLine(), out decimal salary)
                || salary <= 0
                || salary > 99999999.99m
                || decimal.Round(salary, 2) != salary)
            {
                throw new ArgumentException("Enter a valid salary with up to two decimal places.");
            }

            return salary;
        }

        static string ReadText(string message, int maxLength)
        {
            Console.Write(message);

            string? value = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
                throw new ArgumentException("Invalid text input.");

            return value;
        }
    }
}