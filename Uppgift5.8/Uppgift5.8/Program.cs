using System;
namespace Uppgift5p8
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = {390, 454, 128, 256, 512};
            for (int i = 0; i < tal.Length; i++)
            {
                string text = tal[i].ToString();
                for (int j = 0; j < text.Length; j++)
                {
                    Console.Write(text[j]);
                    Thread.Sleep(100);
                }
                Console.WriteLine();
                Thread.Sleep(500);
            }
        }
    }
}
