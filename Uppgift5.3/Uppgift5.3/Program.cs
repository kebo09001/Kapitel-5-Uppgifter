using System;
namespace Uppgift5p3
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] frågor = new string[] {"Vad kallas tre på finska?", "När skapades HTML? (år)", "Hur lång är Burj Khalifa? (i meter)", "När slutade det andra världskriget? (i år="};
            string[] svar = new string[] {"kolmen", "1989", "828 meter", "1945"};
            Console.WriteLine("Välj en fråga 1 till 4.");
            int val = int.Parse(Console.ReadLine());
            Console.WriteLine(frågor[val - 1]);
            string UserSvar = Console.ReadLine();
            if (UserSvar == svar[val-1])
            {
                Console.WriteLine("Rätt!");
            }
            else
            {
                Console.WriteLine("Fel.");
            }
        }
    }
}