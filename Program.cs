using System;
namespace Väderprognos;
class Program
{
    static void Main()
    {
        Console.WriteLine("Hur många dagar vill du simulera?");
        int dagar = int.Parse(Console.ReadLine());
        Random rnd = new Random();
        int sum = 0;

        for (int i = 1; i <= dagar; i++)
        {
            int temp = rnd.Next(-20, 41);
            Console.WriteLine($"Dag {i}: {temp}°C");
            sum += temp;
        }

        double genomsnitt = (double)sum / dagar;
        Console.WriteLine($"Genomsnittstemperatur: {genomsnitt:F1}°C");
    }
}
