using System;

public class Program
{
    public static void Main(String[] args)
    {
        Console.WriteLine("Enter a number:");
        int a = int.Parse(Console.ReadLine());
        if (a % 2 == 0)
        {
            Console.WriteLine("Num is even");

        }
        else
        {
            Console.Write("number is odd");
        }

    }
}