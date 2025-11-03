using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niaswjfuijaef
{
    internal class Program
    {
        static void evenOroddfunc()
        {
            int num;
            Console.Write("Enter a number: ");
            num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine("The number is even");
            }
            else
            {
                Console.WriteLine("The number is odd");
            }
        }

        static void tempFunc()
        {
            Console.Write("enter the current temp outside: ");
            double temp = int.Parse(Console.ReadLine());

            if (temp < 0)
            {
                Console.WriteLine("its freezing outside");
            }
            else if (temp < 30)
            {
                Console.WriteLine("its nice outside");
            }
            else if (temp > 30)
            {
                Console.WriteLine("its very hot outside");
            }
        }

        static void passwordFunc()
        {
            int password = int.Parse(Console.ReadLine);
        }
        static void Main(string[] args)
        {
            evenOroddfunc();
            tempFunc();
        }
    }
}
