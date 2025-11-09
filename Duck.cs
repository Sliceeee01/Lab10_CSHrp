namespace lab10;
public class Duck  : IFlier, ISwimmer
{
    public void Fly() => Console.WriteLine("Утка летит!");
    public void Swim() => Console.WriteLine("Утка плывет");

}

