using System;

class Program
{
    static void Main(string[] args)
    {
        DataGeneric<string> dataNIM = new DataGeneric<string>("103082400025");
        dataNIM.PrintData();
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