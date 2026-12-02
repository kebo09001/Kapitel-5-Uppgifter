using System;
namespace Uppgift5p7
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string[] FolkrikasteLänder = new string[] {"1. Kina", "2. Indien", "3. USA", "4. Indonesien", "5. Pakistan"};
                for (int i = 0; i < FolkrikasteLänder.Length; i++)
                {
                    Console.WriteLine(FolkrikasteLänder[i]);
                }
                Console.WriteLine("Vilka länder vill du visa igen? Skriv in deras nummer separerat av mellanslag.");
                string UserSvar = Console.ReadLine();
                for (int i = 0; i < UserSvar.Length; i++)
                {
                    if (UserSvar[i] == ' ')
                    {
                        continue;
                    }
                    else if(int.Parse(UserSvar[i].ToString()) > 5 || int.Parse(UserSvar[i].ToString()) < 1)
                    {
                        Console.WriteLine("Ogiltligt nummer.");
                    }
                    else
                    {
                        Console.WriteLine(FolkrikasteLänder[int.Parse(UserSvar[i].ToString()) - 1]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Fel: {e.Message}");
            }
        }
    }
}