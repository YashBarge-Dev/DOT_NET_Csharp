using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    class Employee
    {
        private int empID;
        private string name;
        private double basicSal,HRA,DA, grossSal;

        public void cal_HRA()
        {
            HRA = basicSal * 0.20;
        }
        public void cal_DA()
        {
            DA = basicSal * 0.10;
        }
        public void cal_grossSAl()
        {
            grossSal = basicSal + HRA + DA;
        }
        public void displayEMP(int id, string name,double sal)
        {
            this.empID = id;
            this.name = name;
            this.basicSal = sal;
            cal_HRA();
            cal_DA();
            cal_grossSAl();
            Console.WriteLine("Emp ID : " + empID);
            Console.WriteLine("Emp Name : " + name);
            Console.WriteLine("Basic Salary : "+basicSal);
            Console.WriteLine("HRA allowance : "+HRA);
            Console.WriteLine("Dearness Allowance : "+DA);
            Console.WriteLine("Gross Salary : "+grossSal);
        }
    }
}
