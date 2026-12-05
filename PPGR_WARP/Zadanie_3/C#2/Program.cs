using System;

class Program
{
    static void Main()
    {
        Console.Write("podaj liczbę: ");
        int liczba = int.Parse(Console.ReadLine());

        int cyfryCount = 0;
        int suma = 0;

        while (liczba > 0)
        {
            int cyfra = liczba % 10;
            suma = suma + cyfra;
            cyfryCount++;
            liczba = liczba / 10;
        }

        Console.WriteLine("Liczba cyfr: " + cyfryCount);
        Console.WriteLine("Suma cyfr: " + suma);
    }
}