using System;

namespace patternPrinting
{
    class Program
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Pattern 1 :");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Pattern 2 :");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine();
            Console.WriteLine("Pattern 3 :");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <=5 ; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
    }
} 