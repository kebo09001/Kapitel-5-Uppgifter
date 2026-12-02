using System;
namespace Uppgift5p11
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 61, 51414, -1321, 312345, 61123, -56223, 5601 };
            int median = 0;
            for (int i = 0; i < tal.Length; i++)
            {
                int mindre = 0;
                int större = 0;
                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[j] < tal[i])
                    {
                        mindre++;
                    }
                    if (tal[j] > tal[i])
                    {
                        större++;
                    }
                }
                if (mindre == större)
                {
                    median = tal[i];
                }
            }
            Console.WriteLine($"Medianen är: {median}");
        }
    }
}