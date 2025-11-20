namespace gibiocena
{
    internal class program
    {
        static void Main(string[] args)
        {
            int licznik_prob = 3;
            int licznik = 1;
            while(licznik_prob > 0)
            {
                Console.Write("Podaj nazwę login: ");
                string nazwa_uzytkownika = Console.ReadLine();
                Console.Write("Podaj hasło: ");
                string haslo = Console.ReadLine();
                if(nazwa_uzytkownika == "admin" && haslo == "pass123")
                {
                    Console.WriteLine($"Logowanie udane! udało Ci się zalogować w: {3-licznik_prob+1} próbie");
                    return;
                }
                else
                {
                    licznik++;
                    licznik_prob--;
                    Console.WriteLine($"Nieprawidłowa nazwa użytkownika lub hasło. Pozostało prób: {licznik_prob}");
                }
            }
        }
    }
}