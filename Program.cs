using System;
public class Employee
{
    private string name;
    private double salary;

    public string Name
    {
  
        {
            return name;
        }
        set
        {
            name = value;
        }
    }

    public double Salary
    {
        get
        {
            return salary;

        }
        set
        {
            if (value >= 0)
            {
                salary = value;

            }
            else
            {
                Console.WriteLine("Salary cant be negative");
            }
        }
    }

    
    public static void Main(string[] args)
    {

        Employee emp = new Employee();
        emp.name = "Rakshya khadka";
        emp.salary = 50000;

        Console.WriteLine("Employee name and salary is: " + emp.name + " " + emp.salary);
    }

}