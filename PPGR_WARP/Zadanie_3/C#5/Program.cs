using System;

class Program
{
    static void Main()
    {
        Console.Write("podaj n: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            int kwadrat = i * i;
            Console.WriteLine(i + " - kwadrat: " + kwadrat);
        }
    }
}