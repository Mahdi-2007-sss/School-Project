namespace ConsoleApp1.Entities;

public class Teacher : Human, ITeacher
{
    public SubjectTeach SubjectTeach { get; set; } = new();

    public TeacherEducation TeacherEducation { get; set; } = new();

    public int TeachExperience { get; set; }

    public override decimal Salary { get; set; }

    public override void PersonalDetails()
    {
        Console.WriteLine("I am a teacher");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"Experience: {TeachExperience} years");
    }

    public override void Job()
    {
        Console.WriteLine("Teachers job is teaching ");
    }

    public override void DoWork()
    {
        Console.WriteLine("Teacher teaches students");
    }

    public void TakeExam()
    {
        Console.WriteLine("Teacher takes an exam");
    }

    public void PunishStudent()
    {
        Console.WriteLine("Teacher punishes a student");
    }

    public void Admire()
    {
        Console.WriteLine("Teacher admires a student");
    }

    public void AskQuestion()
    {
        Console.WriteLine("Teacher asks a question");
    }

    public override void Makemoney()
    {
        Console.WriteLine("Teacher makes 15 toman money");
    }

    public override void Earnmoney()
    {
        Console.WriteLine("Teacher earns 3 toman");
    }

    public override sealed void Teach()
    {
        Console.WriteLine("Teacher teaches students");
    }
}