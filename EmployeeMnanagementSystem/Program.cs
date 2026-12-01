using System.Text.Json;
namespace Employee_Managment_System
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            static void Main(string[] args)
            {
                // Load employees from JSON file
                List<Employee> employees = LoadEmployees();

                // Check if employees exist
                if (employees.Count == 0)
                {
                    Console.WriteLine("No employees found.");
                    return;
                }

                // Display employees
                Console.WriteLine("========== Employee Management System ==========");

                foreach (Employee employee in employees)
                {
                    employee.PrintEmployeeInfo();
                    Console.WriteLine("----------------------------------------");
                }
            }

        }
        
        public static IEnumerable<Employee> GetActiveEmplyees(List<Employee> employees)
        {
            foreach (Employee employee in employees)
            {
                if (employee.state == EmployeeState.Active)
                {
                    yield return employee;
                }
            }
        }
        public static int FindEmployeeBySalary(List<Employee> employees, decimal Salary)
        {
            int Count = 0;
            bool found = false;
            foreach (Employee employee in employees)
            {

                if (employee.salary == Salary)
                {
                    Console.WriteLine(employee);
                    found = true;
                    Count++;
                }

            }
            if (!found)
            {
                Console.WriteLine("Not found Employee you salary Equal requirment salary");
            }
            return Count;
        }
        public static void UpdateEmployeeSalary(List<Employee>employees,Dictionary<int, Employee> employeeDictionary, int id, decimal newsalary)
        {
            Employee? test = FindEmployeeById(employeeDictionary, id);
            if (test != null)
            {
                test.UpdateSalary(newsalary);
                SaveEmployee(employees);
            }
            else
            {
                Console.WriteLine("Employee not found");
            }

        }
        public static void DeleteEmployee(List<Employee> employees, Dictionary<int, Employee> employeeDictionary, int id)
        {
            if (employeeDictionary.TryGetValue(id, out Employee? employee))
            {
                employees.Remove(employee);
                employeeDictionary.Remove(employee.ID);
                SaveEmployee(employees);
                Console.WriteLine("Employee deleted Successfully");
            }

            else
            {
                Console.WriteLine("Employee not found");
            }
        }
        public static Employee? FindHighestSalary(List<Employee> employees)
        {
            if (employees == null || employees.Count == 0)
                return null;

            Employee? highst = null;
            foreach (var emp in employees)
            {

                if (emp.state != EmployeeState.Resigned)
                {
                    if (highst == null || emp.salary > highst.salary)
                    {
                        highst = emp;
                    }
                }

            }
            return highst;

        }
        public static Employee? FindEmployeeById(Dictionary<int, Employee> employeeDictionary, int id)
        {
            employeeDictionary.TryGetValue(id, out Employee? value);
            
                return value;
 
        }


        public static void AddEmployee(List<Employee> employees, Dictionary<int, Employee> employeeDictionary, Employee newEmployee)
        {

            if (employeeDictionary.ContainsKey(newEmployee.ID))
            {
                Console.WriteLine("Employee is already is exist");
                return;
            }

            employees.Add(newEmployee);
            employeeDictionary.Add(newEmployee.ID, newEmployee);
            SaveEmployee(employees);
            Console.WriteLine("Employee Add Successfully");
        }
        public static void SaveEmployee(List<Employee> employees)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };
            string json=JsonSerializer.Serialize(employees,options);
            File.WriteAllText("employees.json", json);
        }
        public static List<Employee> LoadEmployees()
        {
            if (!File.Exists("employees.json"))
                return new List<Employee>();
            string json = File.ReadAllText("employees.json");
            List<Employee>? employees = JsonSerializer.Deserialize<List<Employee>>(json);
            return employees ?? new List<Employee>();
        }
    }
}
