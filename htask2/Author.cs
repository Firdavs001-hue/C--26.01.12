namespace htask2;

public class Author
{
    private string _name = string.Empty;
    private string _nationality = string.Empty;
    private int _age;

    public void GetName(string name)
    {
        _name = name;
    }
    public void GetAge(int age)
    {
        _age = age;
    }
    public void GetNationality(string nationality)
    {
        _nationality = nationality;
    }

    public void Introduce()
    {
        Console.WriteLine($"My name is {_name}. I am {_age} years old. I am {_nationality}.");
    }

    public void CelebrateBirthday()
    {
        Console.WriteLine($"The celebrate year is {_age + 1}");
    }
}
