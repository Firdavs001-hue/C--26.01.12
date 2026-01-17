namespace htask3;

public class User
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public bool IsLoggedIn { get; private set; }

    public User(string firstName, string lastName, string username, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        Password = password;
        IsLoggedIn = false;
    }

     public void Login(string username, string password)
    {
        if (Username == username && Password == password)
        {
            IsLoggedIn = true;
            Console.WriteLine("Пользователь успешно зарегистрирован");
        }
        else
        {
            Console.WriteLine("Ваш пароль или имя пользователя неверны");
        }
    }

    public void Logout()
    {
        IsLoggedIn = false;
    }

    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} - {IsLoggedIn}";
    }
}


