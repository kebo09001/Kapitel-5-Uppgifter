using System;
namespace Uppgift5p12
{
    class Program
    {
        static void Main(string[] args)
        {
            int antalTärningar = 5;
            int antalSidor = 6;
            int[] tärningar = new int[antalTärningar];
            bool[] låsta = new bool[antalTärningar];
            Random slump = new Random();
            for (int i = 0; i < antalTärningar; i++)
            {
                tärningar[i] = slump.Next(1, antalSidor + 1);
            }
            while (true)
            {
                Console.WriteLine("Tärningskast:");
                for (int i = 0; i < antalTärningar; i++)
                {
                    Console.WriteLine($"Tärning {i + 1}: {tärningar[i]}");
                }
                int antalLåsta = 0;
                for (int i = 0; i < antalTärningar; i++)
                {
                    if (låsta[i])
                    {
                        antalLåsta++;
                    }
                }
                if (antalLåsta == antalTärningar)
                {
                    break;
                }
                Console.WriteLine("Vilka tärningar vill du låsa?");
                Console.WriteLine("Skriv nummer separerade med mellanslag.");
                string inmatning = Console.ReadLine();
                string[] val = inmatning.Split(' ');
                for (int i = 0; i < val.Length; i++)
                {
                    int nummer;
                    if (int.TryParse(val[i], out nummer))
                    {
                        if (nummer >= 1 && nummer <= antalTärningar)
                        {
                            låsta[nummer - 1] = true;
                        }
                    }
                }
                for (int i = 0; i < antalTärningar; i++)
                {
                    if (!låsta[i])
                    {
                        tärningar[i] = slump.Next(1, antalSidor + 1);
                    }
                }
            }
            Console.WriteLine("Alla tärningar är låsta!");
        }
    }
}