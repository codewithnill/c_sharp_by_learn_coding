using System;

namespace Array
{
    class Program
    {
        public static void Main(String[] args)
        {
            int[,] a = new int[2,2];
            Console.WriteLine("Enter array elements : ");
            for (int i = 0; i < 2; ++i)
            { // row
                for (int j = 0; j < 2; ++j)
                { // col
                    a[i,j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("Matrix array elements : ");
            for (int i = 0; i < 2; ++i)
            { // row
                for (int j = 0; j < 2; ++j)
                { // col
                    Console.Write(a[i,j] + " ");
                }
                
                Console.WriteLine();
            }
        }
    }
}