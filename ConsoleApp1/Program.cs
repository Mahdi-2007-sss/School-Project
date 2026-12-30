using System.Data.Common;
using ConsoleApp1.Entities;


Console.WriteLine("Hello world");


var S1 = new Student();

Console.WriteLine("*** STUDENT ***");

S1.PersonalDetails();
S1.Job();
S1.DoWork();


var T1 = new Teacher();
Console.WriteLine("*** TEACHER ***");

T1.PersonalDetails();
T1.Job();
T1.DoWork();


var SM1 = new SchoolManager();
Console.WriteLine("*** SCHOOL MANAGER ***");

SM1.PersonalDetails();
SM1.Job();
SM1.DoWork();


Console.WriteLine("End world");


