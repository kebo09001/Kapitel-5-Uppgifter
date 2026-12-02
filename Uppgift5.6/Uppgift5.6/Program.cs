using System;
namespace Uppgift5p6
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Skriv in 5 stycken fyrsiffriga tal, separerade med asterisker. (*)");
                string UserSvar = Console.ReadLine();
                int[] tal = new int[5];
                int talPosition = 0;
                for (int i = 0; i < UserSvar.Length; i += 5)
                {
                    string TempTal = "";
                    for (int j = 0; j < 4; j++)
                    {
                        TempTal += UserSvar[i + j];
                    }

                    tal[talPosition] = int.Parse(TempTal);
                    talPosition++;
                }
                long produkt = (long)tal[0] * tal[1] * tal[2] * tal[3] * tal[4];
                Console.WriteLine($"Produkten blir: {produkt}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Fel: {e.Message}");
            }
        }
    }
}