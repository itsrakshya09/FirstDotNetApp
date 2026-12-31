//5. Temperature Converter – Celsius to Fahrenheit.

using System;

public class TempConverter
{
    public static void Main(string[] args)
    {
        int celsius;
        double fahrenheit;

        Console.WriteLine("enter value of celsium:");
        celsius = Convert.ToInt32(Console.ReadLine());

        fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine("Temperature in Fahrenheit: " + fahrenheit);

    }
}