using System;
using System.Transactions;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter any 3 numbers: ");
       int num1 = Convert.ToInt32(Console.ReadLine());
        int num2 = Convert.ToInt32(Console.ReadLine());
        int num3 = Convert.ToInt32(Console.ReadLine());

        if(num1>num2 && num1 > num3)
        {
            Console.WriteLine("Largest num is :" + num1);
        }

        else if(num2 > num1 && num2 > num3)
        {
            Console.WriteLine("Largest num is :" + num2);
        }

        else if (num3 >num2 && num3 >num1)
        {
            Console.WriteLine("Largest num is :" + num3);
        }


    }
}