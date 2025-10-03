using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    public class Circle : IColoredShape
    {
        private string color { get; set; }

        public Circle(string color)
        {
            if (!string.IsNullOrWhiteSpace(color)) this.color = color;
        }

        public void Draw()
        {
            if (string.IsNullOrWhiteSpace(color)) Console.WriteLine("Circle have drawed without color");

            else Console.WriteLine($"Circle have drawed and the color of your circle is {color}");
        }

        public void SetColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color)) Console.WriteLine("Error: color can't be empty!");

            else
            {
                this.color = color;
                Console.WriteLine($"The color of your circle has changed to {color}");
            }

        }
    }
}
