namespace ConsoleApp1.Entities;

public class Board : Things
{
    public string? BlackBoard { get; set; }

    public string? WhiteBoard { get; set; }

    public virtual void WriteOnIt()
    {
        Console.WriteLine("we can write on board");
    }

    public virtual void CleanBoard()
    {
        Console.WriteLine("Board is cleane");
    }
}
