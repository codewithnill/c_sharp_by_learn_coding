using System;

namespace First {
    class Variables
    {
        static void Main(string[] args)
        {
            int a = 10; // 4 bytes
            a = 20;
            Console.WriteLine("The value of a is " + a);

            double num = 10.69; // 8 bytes
            Console.WriteLine("The value of num is " + num);
        }
    }
}

