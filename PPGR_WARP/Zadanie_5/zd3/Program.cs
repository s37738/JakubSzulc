using System;

class Program
{
    static void Main()
    {
        int[] tab = new int[10];
        Console.WriteLine("Podaj 10 liczb:");

        int wczytane = 0;
        while (wczytane < 10)
        {
            string linia = Console.ReadLine();
            if (linia == null) break;
            string[] czesci = linia.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < czesci.Length && wczytane < 10; i++)
            {
                tab[wczytane] = int.Parse(czesci[i]);
                wczytane++;
            }
        }

        Console.WriteLine("Tablica przed sortowaniem:");
        WypiszTablice(tab);

        int[] rosnaco = new int[tab.Length];
        for (int i = 0; i < tab.Length; i++)
        {
            rosnaco[i] = tab[i];
        }

        // Sortowanie bąbelkowe - rosnąco
        for (int i = 0; i < rosnaco.Length - 1; i++)
        {
            for (int j = 0; j < rosnaco.Length - 1 - i; j++)
            {
                if (rosnaco[j] > rosnaco[j + 1])
                {
                    int temp = rosnaco[j];
                    rosnaco[j] = rosnaco[j + 1];
                    rosnaco[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Tablica po sortowaniu rosnącym:");
        WypiszTablice(rosnaco);

        int[] malejaco = new int[tab.Length];
        for (int i = 0; i < tab.Length; i++)
        {
            malejaco[i] = tab[i];
        }

        // Sortowanie bąbelkowe - malejąco
        for (int i = 0; i < malejaco.Length - 1; i++)
        {
            for (int j = 0; j < malejaco.Length - 1 - i; j++)
            {
                if (malejaco[j] < malejaco[j + 1])
                {
                    int temp = malejaco[j];
                    malejaco[j] = malejaco[j + 1];
                    malejaco[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Tablica po sortowaniu malejącym:");
        WypiszTablice(malejaco);
    }

    static void WypiszTablice(int[] t)
    {
        for (int i = 0; i < t.Length; i++)
        {
            Console.Write(t[i] + (i < t.Length - 1 ? " " : ""));
        }
        Console.WriteLine();
    }
}