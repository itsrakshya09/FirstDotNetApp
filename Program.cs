using System;
namespace GradeCalulator
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Enter your score: ");
            int score = Convert.ToInt32(Console.ReadLine());

            if (score >= 90)
            {
                Console.WriteLine("Greatttt, but a single sheet of paper doesnt matter");

            }
            else if (score >= 80)
            {
                Console.WriteLine("Cool, but try being cooler");

            }
            else if (score <= 45)
                    {
                Console.WriteLine("Bro you failed, go study");
            }
        }
    }
}