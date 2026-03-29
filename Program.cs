using System;

public class HaloGeneric
{
    public void SapaUser<T>(T x)
    {
        Console.WriteLine($"Halo user {x}");
    }
}

public class DataGeneric<T>
{
    private T data;

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();

        string namaPraktikan = "RifqieAghyl";

        halo.SapaUser(namaPraktikan);

        string nim = "103022400138";

        DataGeneric<string> objData = new DataGeneric<string>(nim);

        objData.PrintData();
    }
}