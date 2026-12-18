using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Son kiriting: ");
        int son = int.Parse(Console.ReadLine());

        string natija = (son % 2 == 0) ? "Juft son" : "Toq son";

        Console.WriteLine(natija);
    }
}
