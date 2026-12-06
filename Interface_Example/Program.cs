using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Example
{
    internal interface IShape
    {
        void CalculateArea();
    }
    class Circle : IShape
    {
        public float area, r;
        public Circle(float rad)
        {
            r = rad;
        }
        public void CalculateArea()
        {
            Console.WriteLine("Area of Circle : " + (r * r * 3.14));
        }
    }
    class Rectangle : IShape
    {
        public float area_rect,length,breadth;
        public Rectangle(float len,float bd)
        {
            length=len;
            breadth=bd;
        }
        public void CalculateArea()
        {
            Console.WriteLine("Area of Rectangle : " + (length*breadth));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle r1 = new Rectangle(20, 30);
            Circle c1 = new Circle(25);
        }
    }
}
