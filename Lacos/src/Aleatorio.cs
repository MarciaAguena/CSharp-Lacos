using System;
namespace Lacos{
    public class Aleatorio
    {
        public static void main()
        {
            Random random = new Random();
            Console.WriteLine("Sorteando um número entre 1 e 10");

            // random.Next(min, max) - sorteia um número inteiro entre min e (max-1)
            for (int i = 0; i < 10; i++)
                Console.WriteLine("Sorteado: " + random.Next(1, 11));
        }
    }
}