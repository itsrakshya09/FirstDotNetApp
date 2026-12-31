//4. Age Calculator – Calculate age from birth year.

using System;
 public class AgeCalculator
{
    public static void Main(string[] aargs)
    {
        int byear, cyear, age;
        Console.WriteLine("Enter your birthyear:");
         byear = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter the current year:");
         cyear = Convert.ToInt32(Console.ReadLine());

        age = cyear - byear;
        Console.WriteLine("Your current age is : " + age );
    }
}