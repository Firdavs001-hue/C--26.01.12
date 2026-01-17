namespace htask1;

public class Rectangle
{
    public decimal Width{get;set;}
    public decimal Height{get;set;}
    public string Color{get;set;} = string.Empty;

    public void GetPerimetr()
    {
        Console.WriteLine($"The perimetr of rectengle is {2*(Width + Height)}");
    }

    public void GetArea()
    {
        Console.WriteLine($"The area of {Color} rectengle is {Width*Height}");
    }
}
