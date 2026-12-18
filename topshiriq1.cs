using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Birinchi butun sonni kiriting (a): ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ikkinchi butun sonni kiriting (b): ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"Yig'indi: {a + b}");
        Console.WriteLine($"Ayirma: {a - b}");
        Console.WriteLine($"Ko'paytma: {a * b}");
        Console.WriteLine($"Butun bo'linma: {a / b}");
        Console.WriteLine($"Qoldiq: {a % b}");
    }
}
