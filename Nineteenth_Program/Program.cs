using System;

namespace Nineteenth_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 19:
            // Check whether a number is palindrome.

            Console.Write("Enter number: ");
            int n = int.Parse(Console.ReadLine());
            int temp = n, rev = 0;

            while (n > 0)
            {
                rev = rev * 10 + n % 10;
                n /= 10;
            }

            if (temp == rev)
                Console.WriteLine("It is a Palindrome");
            else
                Console.WriteLine("It is not a Palindrome");

            Console.ReadLine();
        }
    }
}
