using System;
namespace Uppgift5p9
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = new string[1000];
            int antal = 0;
            string svar = "ja";
            while (svar.ToLower() == "ja" && antal < 1000)
            {
                Console.WriteLine("Skriv in ett namn:");
                namn[antal] = Console.ReadLine();
                antal++;
                if (antal < 1000)
                {
                    Console.WriteLine("Vill du skriva in ett namn till? (J/N)");
                    svar = Console.ReadLine();
                }
            }
            Console.WriteLine("Vilket namn vill du söka efter?");
            string sökNamn = Console.ReadLine();
            int träffar = 0;
            for (int i = 0; i < antal; i++)
            {
                if (namn[i].ToLower() == sökNamn.ToLower())
                {
                    träffar++;
                }
            }
            Console.WriteLine($"Namnet förekommer {träffar} gånger.");
        }
    }
}