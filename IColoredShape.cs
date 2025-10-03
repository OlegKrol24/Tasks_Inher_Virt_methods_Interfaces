using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks_Inher_Virt_methods_Interfaces
{
    public interface IColoredShape : IShape
    {
        void SetColor(string color);
    }
}
