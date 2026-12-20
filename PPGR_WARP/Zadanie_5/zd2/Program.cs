using System;

class Program
{
    static void Main()
    {
        int[] tab = new int[8];
        Console.WriteLine("Podaj 8 liczb:");

        int wczytane = 0;
        while (wczytane < 8)
        {
            string linia = Console.ReadLine();
            if (linia == null) break;
            string[] czesci = linia.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < czesci.Length && wczytane < 8; i++)
            {
                tab[wczytane] = int.Parse(czesci[i]);
                wczytane++;
            }
        }

        Console.WriteLine("Tablica początkowa:");
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + (i < tab.Length - 1 ? " " : ""));
        }
        Console.WriteLine();

        int ostatni = tab[tab.Length - 1];
        for (int i = tab.Length - 1; i > 0; i--)
        {
            tab[i] = tab[i - 1];
        }
        tab[0] = ostatni;

        Console.WriteLine("\nTablica po przesunięciu:");
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + (i < tab.Length - 1 ? " " : ""));
        }
        Console.WriteLine();
    }
}