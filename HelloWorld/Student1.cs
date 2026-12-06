using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    class Student1
    {
        private int studID;
        private string studName;
        private float m1,m2,m3;

        public Student1()
        {
            studID = 00;
            studName = "Default";
            m1 = m2 = m3 = 0;
        }
        public Student1(int studID, string studName, float m1, float m2, float m3)
        {
            this.studID = studID;
            this.studName = studName;
            this.m1 = m1;
            this.m2 = m2;
            this.m3 = m3;
        }
        public void displayDetails()
        {
            Console.WriteLine("ID : " + studID);
            Console.WriteLine("Name : " + studName);
            Console.WriteLine("Marks 1 : " + m1);
            Console.WriteLine("Marks 2 : " + m2);
            Console.WriteLine("Marks 3 : " + m3);
          
        }
    }
}
