namespace task2;

public class Post
{
    public string  Text = string.Empty;
    public int likes = 0;
    private List<string> coments = new List<string>();
    
    public void SetPost(string name)
    {
        Console.WriteLine($"This is {name} post");
    }

    public int AddLike()
    {
        return likes++;
    }

    public List<string> AddComment(string comment)
    {
        coments.Add(comment);
        return coments;
    }

    public void GetInfo()
    {
        Console.WriteLine($"The post text: {Text}");
        Console.WriteLine($"You have {likes} likes");
        Console.WriteLine("=====Comments=====");
        if(coments.Count == 0)
        {
            Console.WriteLine("We do not have any comments");
        }
        else
        {
            foreach (var item in coments)
            {
                Console.WriteLine("-" + item);
            }
        }
    }
}
