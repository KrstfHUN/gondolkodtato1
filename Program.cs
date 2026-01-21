using System;
using System.Collections.Generic;

namespace EletkorFeladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Testvér életkora - számjegy felcserélés ===\n");
            Console.WriteLine("Feladat: Ha felcserélném a testvérem jelenlegi életkorában");
            Console.WriteLine("a számokat, akkor egy évvel idősebb korának kétszeresét kapnám.\n");

            List<int> megoldasok = new List<int>();
            for (int kor = 10; kor < 100; kor++)
            {
                int a = kor / 10;
                int b = kor % 10;

                int felcserelt = 10 * b + a;
                int egyEvvelIdosebb = kor + 1;
                int ketszerese = 2 * egyEvvelIdosebb;

                if (felcserelt == ketszerese)
                {
                    megoldasok.Add(kor);
                    Console.WriteLine($"Megoldás találva: {kor} év");
                    Console.WriteLine($"  - Jelenlegi életkor: {kor}");
                    Console.WriteLine($"  - Felcserélt számjegyek: {felcserelt}");
                    Console.WriteLine($"  - Egy évvel idősebb: {egyEvvelIdosebb}");
                    Console.WriteLine($"  - Annak kétszerese: {ketszerese}");
                    Console.WriteLine($"  - Ellenőrzés: {felcserelt} = {ketszerese} ✓");
                    Console.WriteLine();
                }
            }

            if (megoldasok.Count == 0)
            {
                Console.WriteLine("Nincs megoldás a feltételeknek megfelelően.");
            }
            else
            {
                Console.WriteLine($"\nÖsszesen {megoldasok.Count} megoldás található.");
                Console.WriteLine($"A testvér {megoldasok[0]} éves lehet.");
            }

            Console.WriteLine("\nNyomj meg egy billentyűt a kilépéshez...");
            Console.ReadKey();
        }
    }
}