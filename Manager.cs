using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    public class Manager : Employee, IReportable
    {
            public Manager(string name, double salary) : base(name, salary) { }

            public override double CalculateBonus()
            {
                return Salary * 0.2;
            }

            public void GenerateReport()
            {
                Console.WriteLine($"Report for a manager {Name}: a salary - {Salary} UAH, a bonus of - {CalculateBonus()} UAH");
            }
    }
}
