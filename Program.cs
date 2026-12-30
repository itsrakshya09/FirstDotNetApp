//3. Simple Calculator – Addition, subtraction, multiplication and division.
using System;

public class Calculator
{

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the num a: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("enter the num b: ");
        int b = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter the operation");
        string ope = Console.ReadLine();

        switch (ope)
        {
            case "+":
                Console.WriteLine(a + b);
                break;
            case "-":
                Console.WriteLine(a -b);
                break;
            case "*":
                Console.WriteLine(a * b);
                break;
            case "/":
                Console.WriteLine(a / b);
                break;
        }



    }
}