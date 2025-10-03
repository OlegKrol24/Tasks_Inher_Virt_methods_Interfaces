using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    internal class Program
    {
            static void Main(string[] args)
            {
                List<IShape> shapes = new List<IShape>()
                {
                    new Circle("green"),
                    new Circle("yellow"),
                    new Circle("red"),
                    new Circle("purple"),
                    new Circle("blue"),
                    new Circle(""),
                    new Circle("black"),
                    new Circle("gray"),
                    new Circle("brown"),
                    new Circle("orange")
                };

                foreach (IShape shape in shapes) shape.Draw();


                List<Employee> employees = new List<Employee>()
                {
                    new Manager("Dany", 14500.5),
                    new Manager("Frank", 16348),
                    new Manager("Oleh", 21720.2),
                    //new Manager("", 18492.1),
                    //new Manager("Ranny", -23589.9),
                    new Developer("John", 14500.5)
                };

                    Console.WriteLine("Employees and their bonuses:");

                    foreach (var emp in employees)
                    {
                        emp.ToString();

                        // Якщо працівник реалізує IReportable — згенеруємо звіт
                        if (emp is IReportable reportable) reportable.GenerateReport();
                    }
            }
    }
}