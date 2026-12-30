namespace ConsoleApp1.Entities;

public class SchoolManager : Human, ISchoolManager
{
    public override decimal Salary { get; set; }

    public int ExperienceYears { get; set; }

    public override void PersonalDetails()
    {
        Console.WriteLine("I am a school manager");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"Experience: {ExperienceYears} years");
    }

    public override void Job()
    {
        Console.WriteLine("School managers job is managing the school");
    }

    public override void DoWork()
    {
        Console.WriteLine("School manager manages teachers, students and school");
    }

    public void MaintainOrder()
    {
        Console.WriteLine("Maintaining order in school");
    }

    public override sealed void HireStudent()
    {
        Console.WriteLine("SchoolManager hires a student");
    }

    public override sealed void FireStudent()
    {
        Console.WriteLine("SchoolManager fires a student");
    }

    public override void Makemoney()
    {
        Console.WriteLine("SchoolManager makes 20 toman");
    }

    public override void Earnmoney()
    {
        Console.WriteLine("SchoolManager earns 5 toman");
    }

    public override sealed void SchoolManagement()
    {
        Console.WriteLine("Only school manager can manage the school");
    }
}