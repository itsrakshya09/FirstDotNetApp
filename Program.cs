using System;
public class Program
{
    public static void Main(string[] args)
    {
        try
        {

            int age = -5;
            if (age < 0)
            {
                throw new Exception("age cant be neg");  //throw is used  in conditions
            }
        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
}