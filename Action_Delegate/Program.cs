using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Action_Delegate
{
    internal class Program
    {
        static void PrintName(string name)
        {
            Console.WriteLine("Name : "+name);
        }
        static void Main(string[] args)
        {
            Action<string> obj = PrintName;
            obj("Yash");
        }
    }
}
