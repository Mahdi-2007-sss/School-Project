
namespace ConsoleApp1.Entities;

public class Classroom : Things
{
    public Board Board { get; set; } = new();

    public Chair[] Chairs { get; set; } = [];

    public Table[] Tables { get; set; } = [];

    public int[] Window { get; set; } = [];

    public int[] Door { get; set; } = [];

}
