// write a program to compute the sum of first n numbers (without using loop )

using System;

namespace Consolemyfirstapp
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number : " );
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = n * (n + 1) / 2;
            Console.WriteLine("The sum is : " +sum);

        }
    }
}
