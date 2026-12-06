using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HelloWorld
{

//Create a class Student with the following properties:
//StudentId
//StudentName
//Marks1, Marks2, Marks3
//Requirements:
//Create a method AcceptDetails() to accept student details.
//Create a method CalculateAverage() to calculate average marks.
//Create a method DisplayDetails() to display student information.
//Create objects for three students and display their results.
    class Student
    {
        public int Id;
        public string Name;
        public float marks1, marks2, marks3,total,avg;

        public void AcceptDetails(int id,string name,float m1,float m2,float m3)
        {
            this.Id = id;
            this.Name = name;
            this.marks1 = m1;
            this.marks2 = m2;
            this.marks3 = m3;
        }
        public void Cal_Avg()
        {
             total = marks1 + marks2 + marks3;
             avg = total / 3;
        }
        public void Display_Details()
        {
            Console.WriteLine("ID : " + Id + " Name : " + Name);
            Console.WriteLine(" Marks 1 :" + marks1 + " Marks 2 :" + marks2 + " Marks 3 :" + marks3);
            Console.WriteLine("Total : " + total);
            Console.WriteLine("Average Marks : " + avg);
        }
    }
}
