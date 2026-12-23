using Microsoft.Data.SqlClient;
using System.Data;

namespace Employee_Managment_System
{
    public class EmployeeRepository
    {
        private readonly string connectionString =
     Environment.GetEnvironmentVariable("EMPLOYEE_DB_CONNECTION")
     ?? @"Server=.\SQLEXPRESS01;Database=EmployeeManagementDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        public void TestConnection()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            Console.WriteLine("Database connected successfully!");
        }
        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using SqlConnection connection = new SqlConnection(connectionString);

            using SqlCommand command = new SqlCommand("dbo.GetAllEmployees", connection);

            command.CommandType = CommandType.StoredProcedure;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = (int)reader["EmployeeID"];
                string name = (string)reader["Name"];
                decimal salary = (decimal)reader["Salary"];
                string type = (string)reader["EmployeeType"];

                EmployeeState state = (EmployeeState)(byte)reader["EmployeeState"];

                Employee employee;

                if (type.Equals("Developer", StringComparison.OrdinalIgnoreCase))
                {
                    employee = new Developer(id, name, salary,
                        (string)reader["ProgrammingLanguage"]);
                }
                else if (type.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                {
                    employee = new Manager(id, name, salary,
                        (int)reader["TeamSize"]);
                }
                else
                {
                    employee = new Employee(id, name, salary);
                }

                employee.ChangeState(state);

                employees.Add(employee);
            }

            return employees;
        }
        public void UpdateEmployeeSalary(int id, decimal newSalary)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            using SqlCommand command =
                new SqlCommand("dbo.UpdateEmployeeSalary", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = id;

            var salaryParameter = command.Parameters.Add("@NewSalary", SqlDbType.Decimal);
            salaryParameter.Precision = 10;
            salaryParameter.Scale = 2;
            salaryParameter.Value = newSalary;

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void DeleteEmployee(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            using SqlCommand command =
                new SqlCommand("dbo.DeleteEmployee", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void AddEmployee(Employee employee)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = connection.CreateCommand();

            command.CommandType = CommandType.StoredProcedure;

            if (employee is Developer developer)
            {
                command.CommandText = "dbo.AddDeveloper";

                command.Parameters.Add("@ProgrammingLanguage", SqlDbType.NVarChar, 50)
                    .Value = developer.ProgramingLanguage;
            }
            else if (employee is Manager manager)
            {
                command.CommandText = "dbo.AddManager";

                command.Parameters.Add("@TeamSize", SqlDbType.Int)
                    .Value = manager.TeamSize;
            }
            else
            {
                throw new ArgumentException("Unsupported employee type.");
            }

            command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employee.ID;

            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = employee.Name;

            var salary = command.Parameters.Add("@Salary", SqlDbType.Decimal);
            salary.Precision = 10;
            salary.Scale = 2;
            salary.Value = employee.salary;

            connection.Open();
            command.ExecuteNonQuery();
        }
        public Employee? GetEmployeeById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            using SqlCommand command =
                new SqlCommand("dbo.GetEmployeeById", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = id;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            string name = (string)reader["Name"];
            decimal salary = (decimal)reader["Salary"];
            string type = (string)reader["EmployeeType"];

            EmployeeState state = (EmployeeState)(byte)reader["EmployeeState"];

            Employee employee;

            if (type.Equals("Developer", StringComparison.OrdinalIgnoreCase))
            {
                employee = new Developer(id, name, salary,
                    (string)reader["ProgrammingLanguage"]);
            }
            else if (type.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            {
                employee = new Manager(id, name, salary,
                    (int)reader["TeamSize"]);
            }
            else
            {
                employee = new Employee(id, name, salary);
            }

            employee.ChangeState(state);

            return employee;
        }
    }
}