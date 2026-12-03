Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while (again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("***** Generátor - max, min + Fibonacci ***");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Adam Vrabec ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();

    Console.WriteLine("Generovaná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Hledání maxima, minima a jejich umístění
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;

    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }

        if (myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("==============================================");
    Console.WriteLine();

    // =========================================================================
    // NOVÁ ČÁST - Vygenerování Fibonacciho posloupnosti podle hodnoty maxima
    // =========================================================================
    Console.WriteLine("=============================");
    
    if (max <= 0)
    {
        Console.WriteLine($"Pro nekladný počet ({max}) nelze Fibonacciho posloupnost vygenerovat.");
    }
    else if (max == 1)
    {
        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {max}):");
        Console.WriteLine("0");
    }
    else
    {
        // Ošetření horního limitu pro datový typ ulong (94. člen už přesahuje rozsah ulong)
        int limit = max;
        if (max > 94)
        {
            Console.WriteLine($"Upozornění: Hodnota maxima ({max}) je příliš velká. Vypisuji prvních 94 členů (limit datového typu ulong).");
            limit = 94;
        }

        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {limit}):");

        ulong a = 0;
        ulong b = 1;

        // Vypíšeme první dva členy
        Console.Write($"{a}, {b}");

        // Zbývající členy dopočítáme v cyklu (začínáme od indexu 2, protože 0. a 1. člen už máme)
        for (int i = 2; i < limit; i++)
        {
            ulong next = a + b;
            Console.Write($", {next}");
            
            // Posuneme hodnoty pro další iteraci
            a = b;
            b = next;
        }
        Console.WriteLine();
    }
    
    Console.WriteLine("=============================");
    // =========================================================================

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}