namespace ConsoleApp1.Entities;

public abstract class Animal : Alive
{
    public double Weight { get; set; }

    public double Height { get; set; }

    public string? Head { get; set; }

    public string? Freewill { get; set; } ///اختیار

    public virtual void Breathe()
    {
        Console.WriteLine("Animal breathes");
    }

    public void Sleep()
    {
        Console.WriteLine("Animal sleeps");
    }

    public virtual void Move()
    {
        Console.WriteLine("Animal moves");
    }

    public virtual void Growup()
    {
        Console.WriteLine("Animal grows up");
    }
}