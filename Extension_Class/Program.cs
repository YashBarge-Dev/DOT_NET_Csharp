using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extension_Class
{
    public class Employee
    {
        public string name { get; set; }
        public int salary { get; set; }
    }

    public static class EmployeeExtenions
    {
        public static int getAnnSalary(this Employee emp)
        {
            return emp.salary * 12;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.name = "Rahul";
            emp.salary = 20000;

            Console.WriteLine("Ann Salary : "+emp.getAnnSalary());

        }
    }
}
