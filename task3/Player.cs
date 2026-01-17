namespace task3;

public class Player
{
    public string Name{get;set;} = string.Empty;
    public int Number{get;set;} 
    public string Position{get;set;} = string.Empty;
    public string Team{get;set;} = string.Empty;

    public void ScoreGoal()
    {
        Console.WriteLine($"{Name}, number {Number} of {Team} scored");
    }

    public void AssistGoal(string playerName)
    {
        Console.WriteLine($"{playerName} did a beautifull assist for {Name}");
    }

    public void GetInfo()
    {
        Console.WriteLine($"Player of number {Number} plays as {Position} for {Team}, and his name is {Name}");
    }
}
