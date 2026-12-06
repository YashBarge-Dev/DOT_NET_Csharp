using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection_Examples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //non-generic
            ArrayList list = new ArrayList();

            list.Add(10);
            list.Add("Yash");
            list.Add(20.5);

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("------------------------------------------------------------");
            //generic

            List<string> data = new List<string>();

            data.Add("11.1");
            data.Add("22.2");
            data.Add("33.3");

            foreach (var file in data)
            {
                Console.WriteLine(file);
            }
        }
    }
}
