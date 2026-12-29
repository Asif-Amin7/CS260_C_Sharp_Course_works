using System;

namespace FibonacciGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 0;
            double b = 1;
            double next;

            for (int i = 0; i < 50; i++)
            {
                next = a + b;
                if (next > 39088169)
                {
                    break;
                }
                Console.WriteLine(b);
                a = b;
                b = next;
            }
        }
    }
}