using System;
using System.Globalization;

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

        Console.WriteLine();
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + (i < tab.Length - 1 ? " " : ""));
        }
        Console.WriteLine();

        int suma = 0;
        int max = tab[0];
        int min = tab[0];
        int maxIndex = 0;

        for (int i = 0; i < tab.Length; i++)
        {
            suma += tab[i];
            if (tab[i] > max)
            {
                max = tab[i];
                maxIndex = i;
            }
            if (tab[i] < min)
            {
                min = tab[i];
            }
        }

        double srednia = (double)suma / tab.Length;

        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Średnia: " + srednia.ToString(CultureInfo.InvariantCulture));
        Console.WriteLine("Największa liczba: " + max);
        Console.WriteLine("Najmniejsza liczba: " + min);
        Console.WriteLine("Indeks największej liczby: " + maxIndex);

        Console.WriteLine("Liczby większe od średniej:");
        bool pierwszy = true;
        for (int i = 0; i < tab.Length; i++)
        {
            if (tab[i] > srednia)
            {
                if (!pierwszy) Console.Write(" ");
                Console.Write(tab[i]);
                pierwszy = false;
            }
        }
        Console.WriteLine();
    }
}