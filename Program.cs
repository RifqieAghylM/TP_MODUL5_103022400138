using System;

public class HaloGeneric
{
    public void SapaUser<T>(T x)
    {
        Console.WriteLine($"Halo user {x}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();

        string namaPraktikan = "RifqieAghyl";

        halo.SapaUser(namaPraktikan);
    }
}