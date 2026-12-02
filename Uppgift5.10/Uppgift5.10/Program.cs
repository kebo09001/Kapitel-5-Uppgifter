using System;
namespace Uppgift5p10
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 1, 2, 2, 3, 3 };
            int flest = 0;
            for (int i = 0; i < tal.Length; i++)
            {
                int antal = 0;
                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        antal++;
                    }
                }
                if (antal > flest)
                {
                    flest = antal;
                }
            }
            Console.Write("Följande tal är vanligast: ");
            bool första = true;
            for (int i = 0; i < tal.Length; i++)
            {
                int antal = 0;
                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        antal++;
                    }
                }
                if (antal == flest)
                {
                    bool redanUtskrivet = false;
                    for (int k = 0; k < i; k++)
                    {
                        if (tal[k] == tal[i])
                        {
                            redanUtskrivet = true;
                        }
                    }
                    if (!redanUtskrivet)
                    {
                        if (!första)
                        {
                            Console.Write(" och ");
                        }
                        Console.Write(tal[i]);
                        första = false;
                    }
                }
            }
            Console.WriteLine();
        }
    }
}