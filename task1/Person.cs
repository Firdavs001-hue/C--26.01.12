namespace task1;

public class Person
{
    public string _firstName = string.Empty;
    public string _lasttName = string.Empty;
    public int _age;

    public Person(string firstName, string lastName, int age)
    {
        _firstName = firstName;
        _lasttName = lastName;
        _age = age;
    }

    public void GetInfo()
    {
        Console.WriteLine($"{_firstName} {_lasttName} {_age}");
    }
}
