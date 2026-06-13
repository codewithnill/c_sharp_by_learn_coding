using System;

namespace first
{
    class Program
    {
        public static void Main(String[] args)
        {
            int num1, num2;
            Console.Write("Enter num1 : ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter num2 : ");
            num2 = Convert.ToInt32(Console.ReadLine());

            int result = num1 + num2;
            Console.WriteLine("The addition of num1 and num2 is : " + result);
        }
    }
}