using System;
namespace Uppgift5p2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många tal vill du skriva in i en array?");
            int AntalArray = int.Parse(Console.ReadLine());
            int[] heltal = new int[AntalArray];
            Console.WriteLine($"Skriv in {AntalArray} heltal.");
            for (int i = 0; i < AntalArray; i++)
            {
                heltal[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine();
            Console.WriteLine("Här är talen du skrev in");
            for (int i = 0;i < AntalArray; i++)
            {
                Console.WriteLine($"Tal {i+1}: {heltal[i]}");
            }
        }
    }
}