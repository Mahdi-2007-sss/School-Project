namespace ConsoleApp1.Entities;

public class Student : Human, IStudent
{
    public int Grade { get; set; }

    public string? Uniform { get; set; }

    public override void PersonalDetails()
    {
        Console.WriteLine("I am a student");
        Console.WriteLine($"Grade: {Grade}");
        Console.WriteLine($"Uniform: {Uniform}");
    }

    public override void Job()
    {
        Console.WriteLine("Students job is studying");
    }

    public override void DoWork()
    {
        Console.WriteLine("Student must dohomework");
    }

    public sealed override void Learn()
    {
        Console.WriteLine("Student studies lessons");
    }
    public void Punish()
    {
        Console.WriteLine("Student can be punish");
    }
    public void TakeExam()
    {
        Console.WriteLine("Student takes an exam");
    }
}