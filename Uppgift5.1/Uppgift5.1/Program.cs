using System;
namespace Uppgift5p1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] meningar = new string[5];
            meningar[0] = "Jupiter är den största planeten i vår solsystem.";
            meningar[1] = "Gräset är grönt.";
            meningar[2] = "Jorden innehåller 70% vatten.";
            meningar[3] = "Koden skrevs på den 30/11 2026 klockan 14:50.";
            meningar[4] = "Idag är det onsdag.";
            for (int i = 0; i < meningar.Length; i++)
            {
                Console.WriteLine(meningar[i]);
            }
        }
    }
}