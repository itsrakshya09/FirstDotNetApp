
using System;

public class AgeWalaProgram { 

    public static void Main(string[] args) {
    
        Console.WriteLine("Enter your age:");

        int age = Convert.ToInt32(Console.ReadLine());

        int fage = age + 1;

        Console.WriteLine("you will be" + fage + "next year");
    }
}