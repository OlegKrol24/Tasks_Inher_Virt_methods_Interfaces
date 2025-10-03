using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    public class Developer : Employee
    {
        public Developer(string name, double salary) : base(name, salary) { }

        public override double CalculateBonus()
        {
            return Salary * 0.1;
        }
    }
}
