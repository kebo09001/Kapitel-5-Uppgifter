using System;
namespace Uppgift5p4
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = {"Kevin", "Anton", "Martin", "Stefan", "Alexander"};
            string först = namn[0];
            for (int i = 1; i < namn.Length; i++)
            {
                if (string.Compare(namn[i], först) < 0)
                {
                    först = namn[i];
                }
            }
            Console.WriteLine($"Namnet först i bokstavsordning är: {först}");
        }
    }
}