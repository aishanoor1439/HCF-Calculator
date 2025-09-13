using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCFCalculator
{
    internal class Program
    {
        static int HCF(int a, int b)
        {
            if (b == 0)
                return a;
            else
                return HCF(b, a % b);
        }
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int result = HCF(num1, num2);
            Console.WriteLine($"HCF of {num1} and {num2} is: {result}");
        }
    }
}
