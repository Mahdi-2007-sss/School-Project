
namespace ConsoleApp1.Entities;

public class Things : Nothing
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public double Mass { get; set; }

    public int Age { get; set; }

    public Material Material { get; set; } = new();

}
