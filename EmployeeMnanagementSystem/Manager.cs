using System.Text.Json.Serialization;
namespace Employee_Managment_System
{
        public class Manager : Employee
        {
            public int TeamSize {  get;private set; }
        [JsonConstructor]
            public Manager(int id,string name,decimal salary,int teamSize):base(id,name,salary )
            {
                if(teamSize>0)
                TeamSize = teamSize;
                else
                    throw new ArgumentOutOfRangeException(nameof(teamSize));
            }
            public override void PrintEmployeeInfo()
            {
                base.PrintEmployeeInfo();
                Console.WriteLine($"Team Size is {TeamSize}");
            }
        }
    }
