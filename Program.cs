// .Positive or Negative Checker – Identify the sign of a number.

using System;
using System.Security.Cryptography;

public class Program
{
    public static void Main(string[] args)
    {

        Console.WriteLine("Enter a number:");
        int number = Convert.ToInt32(Console.ReadLine());

        if(number== 0)
        {
            Console.WriteLine("The number is Zero");
        }
        else if (number > 0)
        {
            Console.WriteLine("The number is positive");

        }
        else
        {
            Console.WriteLine("the number is negative");
        }
    }
}


