using System;

namespace program000b_generator
{
    class Program
    {
        static void Main(string[] args)
        {
            string again = "a";
            while (again == "a")
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                Console.WriteLine("***** Generátor pseudonáhodných čísel *****");
                Console.WriteLine("*************************************************");
                Console.WriteLine("******************************************");
                Console.WriteLine("************** Adam Vrabec ***************");
                Console.WriteLine("******************************************");
                Console.WriteLine("******************************************");

                // Vstup od uživatele s ošetřením
                Console.Write("Zadejte počet generovaných čísel (n): ");
                int n;
                while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                {
                    Console.Write("Nezadali jste kladné celé číslo. Zadejte n znovu: ");
                }

                Console.Write("Zadejte dolní mez (lowerBound): ");
                int lowerBound;
                while (!int.TryParse(Console.ReadLine(), out lowerBound))
                {
                    Console.Write("Nezadali jste celé číslo. Zadejte lowerBound znovu: ");
                }

                Console.Write("Zadejte horní mez (upperBound): ");
                int upperBound;
                while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
                {
                    Console.Write("Nezadali jste celé číslo nebo je menší než lowerBound. Zadejte upperBound znovu: ");
                }

                Console.WriteLine();
                Console.WriteLine("=================================================");
                Console.WriteLine($"n = {n}");
                Console.WriteLine($"lowerBound = {lowerBound}");
                Console.WriteLine($"upperBound = {upperBound}");
                Console.WriteLine("=================================================");

                // Deklarace pole a generátoru
                int[] myArray = new int[n];
                Random randomNumber = new Random();

                // 1. Generování a výpis náhodných čísel
                Console.WriteLine("\nNáhodná čísla:");
                for (int i = 0; i < n; i++)
                {
                    // upperBound + 1 zajistí, že je horní mez v intervalu zahrnuta
                    myArray[i] = randomNumber.Next(lowerBound, upperBound + 1);
                    Console.Write($"{myArray[i]}; ");
                }
                Console.WriteLine("\n");

                // 2. Hledání prvního maxima a minima
                int max = myArray[0];
                int maxIndex = 0;
                int min = myArray[0];
                int minIndex = 0;
                for (int i = 1; i < n; i++)
                {
                    // Ostrá nerovnost (>) zaručí uložení PRVNÍHO výskytu maxima
                    if (myArray[i] > max)
                    {
                        max = myArray[i];
                        maxIndex = i;
                    }

                    // Ostrá nerovnost (<) zaručí uložení PRVNÍHO výskytu minima
                    if (myArray[i] < min)
                    {
                        min = myArray[i];
                        minIndex = i;
                    }
                }

                Console.WriteLine($"Maximum: {max}");
                Console.WriteLine($"Pozice prvního maxima: {maxIndex}");
                Console.WriteLine($"Minimum: {min}");
                Console.WriteLine($"Pozice prvního minima: {minIndex}\n");

                // 3. Vykreslení přesýpacích hodin (pouze pokud je max >= 3)
                if (max >= 3)
                {
                    Console.WriteLine($"Obrazec přesýpacích hodin (velikost {max}):\n");

                    for (int row = 0; row < max; row++)
                    {
                        // Vzdálenost řádku od nejbližšího okraje (horního nebo spodního)
                        int offset = Math.Min(row, max - 1 - row);
                        
                        // Počet hvězdiček na aktuálním řádku
                        int starsCount = max - 2 * offset;

                        // Barvení: horní polovina azurová (písek nahoře), spodní žlutá (písek dole)
                        if (row < max / 2)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        else if (max % 2 == 1 && row == max / 2)
                        {
                            // Prostřední řádek u lichého maxima (1 hvězdička)
                            Console.ForegroundColor = ConsoleColor.Red;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        }

                        // Odsazení zleva mezerami (2 mezery za každý krok dovnitř)
                        for (int s = 0; s < offset; s++)
                        {
                            Console.Write("  ");
                        }

                        // Výpis hvězdiček oddělených mezerou
                        for (int k = 0; k < starsCount; k++)
                        {
                            Console.Write("* ");
                        }

                        Console.WriteLine();
                    }

                    // Vrácení výchozí barvy konzole
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("Obrazec se nevykreslí, protože maximum je menší než 3.");
                }

                Console.WriteLine("\nPro opakování programu stiskněte klávesu 'a'.");
                again = Console.ReadLine();
            }
        }
    }
}
