namespace ConsoleApp1.Entities;

public class School :Things, ISchool
{

    public Classroom[] Classrooms { get; set; } = [];

    public Teacher[] Teachers { get; set; } = [];

    public Student[] Students { get; set; } = [];

    public SchoolManager SchoolManager { get; set; } = new();

    public Lesson[] Lessons { get; set; } = [];

    public void ShowInformation()
    {
        Console.WriteLine($"School Name: {Name}");
        
    }
}