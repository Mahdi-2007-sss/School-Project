namespace ConsoleApp1.Entities;

public abstract class Human : Animal
{
    public virtual decimal Salary { get; set; }

    public abstract void PersonalDetails();

    public abstract void Job();

    public abstract void DoWork();


    public override void Breathe()
    {
        Console.WriteLine("Human breathes using lungs");
    }

    public virtual void Think()
    {
        Console.WriteLine("Human can think");
    }

    public override void Move()
    {
        Console.WriteLine("Human walks on two feet");
    }

    public virtual void Makemoney()
    {
        Console.WriteLine("Human makes x money");
    }

    public virtual void Earnmoney()
    {
        Console.WriteLine("Human earns y money");
    }

    public override void Growup()
    {
        Console.WriteLine("Human grows up");
    }

    public virtual void SchoolManagement()
    {
        Console.WriteLine("Human can manage school");
    }

    public virtual void Teach()
    {
        Console.WriteLine("Human can teach");
    }

    public virtual void Learn()
    {
        Console.WriteLine("Human can learn");
    }

    public virtual void FireStudent()
    {
        Console.WriteLine("Human can fire student");
    }

    public virtual void HireStudent()
    {
        Console.WriteLine("Human can hire student");
    }
}