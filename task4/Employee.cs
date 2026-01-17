namespace task4;

public class Employee
{
    public string FirstName{get;set;} = string.Empty;
    public string LastName{get;set;} = string.Empty;
    public int Age{get;set;}
    public string Position{get;set;} = string.Empty;
    private decimal Salary{get;set;}

    public void SetSalary(decimal salary)
    {
        Salary = salary;
    }

    public void GetSalary()
    {
        Console.WriteLine($"{FirstName} earns {Salary} for month");
    }
    public void GetInfo()
    {
        Console.WriteLine($"{FirstName} {LastName} works as {Position} for {Salary} per month, and he is {Age}.");
    }
}
