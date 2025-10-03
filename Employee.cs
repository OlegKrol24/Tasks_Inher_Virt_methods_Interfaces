using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    public class Employee
    {
        private string name { get; set; }

        private double salary { get; set; }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name can't be empty!");
                name = value;
            }
        }

        public double Salary
        {
            get => salary;
            set
            {
                if (value < 0) throw new ArgumentException("Salary can't be negative!");
                salary = value;
            }
        }

        public Employee(string name, double salary)
        {
            this.Name = name;
            this.Salary = salary;
        }

        public virtual double CalculateBonus() { return 0; }

        public override string ToString()
        {
            return $"{Name} has a salary: {salary} UAH and a bonus of: {CalculateBonus()} UAH";
        }
    }
}
