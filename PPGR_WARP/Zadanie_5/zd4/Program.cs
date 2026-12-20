using System;

class Program
{
    static void Main()
    {
        int[] tab = new int[12];
        Console.WriteLine("Podaj 12 liczb:");

        int wczytane = 0;
        while (wczytane < 12)
        {
            string linia = Console.ReadLine();
            if (linia == null) break;
            string[] czesci = linia.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < czesci.Length && wczytane < 12; i++)
            {
                tab[wczytane] = int.Parse(czesci[i]);
                wczytane++;
            }
        }

        Console.WriteLine("\nTablica:");
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + (i < tab.Length - 1 ? " " : ""));
        }
        Console.WriteLine();

        int[] unikalne = new int[tab.Length];
        int ileUnikalnych = 0;

        for (int i = 0; i < tab.Length; i++)
        {
            bool juzJest = false;
            for (int j = 0; j < ileUnikalnych; j++)
            {
                if (unikalne[j] == tab[i])
                {
                    juzJest = true;
                    break;
                }
            }
            if (!juzJest)
            {
                unikalne[ileUnikalnych] = tab[i];
                ileUnikalnych++;
            }
        }

        int[] tylkoRaz = new int[tab.Length];
        int ileTylkoRaz = 0;

        Console.WriteLine("\nPowtarzające się liczby:");
        for (int i = 0; i < ileUnikalnych; i++)
        {
            int liczba = unikalne[i];
            int licznik = 0;
            for (int j = 0; j < tab.Length; j++)
            {
                if (tab[j] == liczba)
                {
                    licznik++;
                }
            }

            if (licznik > 1)
            {
                Console.WriteLine(liczba + " - " + licznik + " razy");
            }
            else if (licznik == 1)
            {
                tylkoRaz[ileTylkoRaz] = liczba;
                ileTylkoRaz++;
            }
        }

        Console.WriteLine("\nLiczba unikalnych elementów: " + ileUnikalnych);

        Console.WriteLine("\nLiczby występujące tylko raz:");
        for (int i = 0; i < ileTylkoRaz; i++)
        {
            Console.Write(tylkoRaz[i] + (i < ileTylkoRaz - 1 ? " " : ""));
        }
        Console.WriteLine();
    }
}