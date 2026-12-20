using System;

class Program
{
    static void Main()
    {
        int[,] macierz = new int[4, 4];
        Console.WriteLine("Podaj 16 liczb:");

        int liczba = 0;
        while (liczba < 16)
        {
            string linia = Console.ReadLine();
            if (linia == null) break;
            string[] czesci = linia.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < czesci.Length && liczba < 16; i++)
            {
                int wiersz = liczba / 4;
                int kolumna = liczba % 4;
                macierz[wiersz, kolumna] = int.Parse(czesci[i]);
                liczba++;
            }
        }

        Console.WriteLine("\nTablica:\n");
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                Console.Write(macierz[r, c].ToString().PadRight(3));
            }
            Console.WriteLine();
        }

        int sumaAll = 0;
        int max = macierz[0, 0];
        int parzyste = 0;
        int nieparzyste = 0;

        int[] sumaWierszy = new int[4];
        int[] sumaKolumn = new int[4];

        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                int val = macierz[r, c];
                sumaAll += val;
                sumaWierszy[r] += val;
                sumaKolumn[c] += val;

                if (val > max)
                {
                    max = val;
                }

                if (val % 2 == 0)
                {
                    parzyste++;
                }
                else
                {
                    nieparzyste++;
                }
            }
        }

        Console.WriteLine("\nSuma wszystkich elementów: " + sumaAll);
        Console.WriteLine();

        for (int r = 0; r < 4; r++)
        {
            Console.WriteLine("Suma wiersza " + (r + 1) + ": " + sumaWierszy[r]);
        }
        Console.WriteLine();

        for (int c = 0; c < 4; c++)
        {
            Console.WriteLine("Suma kolumny " + (c + 1) + ": " + sumaKolumn[c]);
        }
        Console.WriteLine();

        Console.WriteLine("Największy element: " + max);
        Console.WriteLine("Liczby parzyste: " + parzyste);
        Console.WriteLine("Liczby nieparzyste: " + nieparzyste);
    }
}