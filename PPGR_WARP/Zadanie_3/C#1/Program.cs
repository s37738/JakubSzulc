using System;

class Program
{
    static void Main()
    {
        Console.Write("podaj n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("podzielne przez 3: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();

        Console.Write("podzielne przez 5: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 5 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();

        Console.Write("podzielne przez 3 i 5: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
}