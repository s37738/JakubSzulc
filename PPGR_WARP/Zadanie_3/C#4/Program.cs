using System;

class Program
{
    static void Main()
    {
        Console.Write("podaj pierwszą liczbę: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("podaj drugą liczbę: ");
        double b = double.Parse(Console.ReadLine());

        Console.WriteLine("1 - dodawanie 2 - odejmowanie 3 - mnożenie 4 - dzielenie");
        Console.Write("wybierz operację: ");
        int opcja = int.Parse(Console.ReadLine());

        switch (opcja)
        {
            case 1:
                Console.WriteLine("wynik: " + (a + b));
                break;
            case 2:
                Console.WriteLine("wynik: " + (a - b));
                break;
            case 3:
                Console.WriteLine("wynik: " + (a * b));
                break;
            case 4:
                if (b == 0)
                {
                    Console.WriteLine("nie można dzielić przez zero!");
                }
                else
                {
                    Console.WriteLine("wynik: " + (a / b));
                }
                break;
            default:
                Console.WriteLine("nieprawidłowy wybór operacji.");
                break;
        }
    }
}