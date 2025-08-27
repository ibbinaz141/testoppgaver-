using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// oppg 1
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 5;
            Console.WriteLine("heltallet har verdien: " + a);
            Console.WriteLine();
        }
    }
}

// oppg 2 
// Moved this class into the same namespace and removed duplicate 'using System;'
namespace ConsoleApp1
{
    internal class Program2
    {
        public static void Main2()
        {
            double x = 5.5;
            double y = 3.3;
            double sum = x + y;
            Console.WriteLine("Summen av x og y er: " + sum);
        }
    }
}
