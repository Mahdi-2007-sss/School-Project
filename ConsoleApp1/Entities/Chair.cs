
namespace ConsoleApp1.Entities;

public class Chair : Things
{
    public int Jack { get; set; }

    public int Wheel { get; set; }

    public ChairModel Model { get; set; } = new();

    public void SitOnIt()
    {

    }

    public void Relaxonit()
    {

    }
}
