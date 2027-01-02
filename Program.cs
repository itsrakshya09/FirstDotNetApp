//8. Vowel or Consonant Checker – Identify an alphabet.

using System;

namespace Alphacalculator
{
    class program
    {
        public static void Main(string[] args)
        {
            Char aplha;
            Console.WriteLine("Enter a char:");
            aplha = Convert.ToChar(Console.ReadLine());

            if(aplha == 'a' || aplha == 'e' || aplha == 'i' || aplha == 'o' || aplha == 'u')
            {
                Console.WriteLine("ITs a vowel");
            }

            else  
            {
                Console.WriteLine("ITs a Consonant");
            }
        }
    }
}
