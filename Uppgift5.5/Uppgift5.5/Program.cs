using System;
namespace Uppgift5p5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Magic 8 Ball: Ställ en fråga. (skriv 'a' för att avsluta.)");
            string[] programsvar = new string[] {"Ja!", "Nej", "Kanske", "Såklart!", "Jag är inte säker på det...", "Aldrig.", "Självklart!", "Hmmm...", "Nähej du!", "Jag vet inte om det.."};
            int ProgramSvarRand;
            while (true)
            {
                string UserSvar = Console.ReadLine();
                if (UserSvar == "a")
                {
                    Console.WriteLine("Avslutar programmet...");
                    break;
                }
                else
                {
                    ProgramSvarRand = Random.Shared.Next(programsvar.Length);
                    Console.WriteLine(programsvar[ProgramSvarRand]);
                }
            }
        }
    }
}