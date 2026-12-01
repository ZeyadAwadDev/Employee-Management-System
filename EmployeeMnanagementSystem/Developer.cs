
using System.Text.Json.Serialization;
namespace Employee_Managment_System
{
        public class Developer : Employee
        {
            public string ProgramingLanguage { get; private set; }
        [JsonConstructor]
            public Developer(int id, string name, decimal salary, string programinglanguage) : base(id, name, salary)
            {
                if (string.IsNullOrWhiteSpace(programinglanguage))
                    throw new ArgumentException("programing language cannot be null or empty",nameof(programinglanguage));
                ProgramingLanguage = programinglanguage;
            }
            public override void PrintEmployeeInfo()
            {
                base.PrintEmployeeInfo() ;
                Console.WriteLine($"Programming Language is {ProgramingLanguage}");
            }

        }
    }

