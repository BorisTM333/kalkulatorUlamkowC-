using System;

class kalkulator
{
    static void Main()
    {
        Console.WriteLine(" ");
        
        Console.Write("Podaj licznik: ");
        int licznik = Convert.ToInt32(Console.ReadLine());
        
        Console.Write("Podaj mianownik: ");
        int mianownik = Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine($"Ułamek wyjściowy: {licznik}/{mianownik}");
        
        int nwd = ObliczNWD(licznik, mianownik);
        
        int nowyLicznik = licznik / nwd;
        int nowyMianownik = mianownik / nwd;
        
        Console.WriteLine($"Ułamek skrócony: {nowyLicznik}/{nowyMianownik}");
        Console.WriteLine($"Skrócono przez: {nwd}");
    }
    
    static int ObliczNWD(int a, int b)
    {
        while (b != 0)
        {
            int reszta = a % b;
            a = b;
            b = reszta;
        }
        return a;
    }
}