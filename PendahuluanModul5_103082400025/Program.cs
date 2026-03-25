using System;
HaloGeneric halo = new HaloGeneric();
halo.SapaUser<string>("Langga");
DataGeneric<string> dataNIM = new DataGeneric<string>("103082400025");
dataNIM.PrintData();

partial class Program
{
    static void Main(string[] args)
    {
        string user = "Langga";
        Console.WriteLine($"Halo user {user}");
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
