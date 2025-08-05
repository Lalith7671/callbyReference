using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace callbyReference
{
    class myclass
    {
        public void add(ref int a)
        {
            a = a + 1500;
            Console.WriteLine("value of a is: " + a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            int x = 1000;
            obj.add(ref x);
            Console.WriteLine("value of x is: " + x);
        }
    }
}
