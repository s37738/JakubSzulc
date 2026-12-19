using System;

class Program
{
    static void Main()
    {
        Console.Write("podaj liczbę: ");
        int liczba = int.Parse(Console.ReadLine());

        int reverse = 0;

        while (liczba > 0)
        {
            int cyfra = liczba % 10;
            reverse = reverse * 10 + cyfra;
            liczba = liczba / 10;
        }

        Console.WriteLine("liczba odwrotna: " + reverse);
    }
}