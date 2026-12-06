using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    class Rectangle
    {
        private double len, bd, area, perimeter;

        public Rectangle(double length, double breadth)
        {
            this.len = length;
            this.bd = breadth;
        }

        public void cal_Area()
        {
            
            area = len * bd;
            Console.WriteLine("Area of Rectangle : " + area);
        }
        public void cal_Peri()
        {
            
            perimeter = len + bd;
            Console.WriteLine("Perimeter of Rectangle : " + perimeter);
        }
    }
}

