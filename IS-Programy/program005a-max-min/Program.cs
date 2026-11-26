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
        }
    }
}
