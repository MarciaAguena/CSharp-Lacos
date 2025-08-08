using System;
namespace Lacos
{
    public class Aninhado_QuadradoDeAsterisco
    {
        public static void main()
        {
            Console.Write("Número de linhas: ");
            int linhas = int.Parse(Console.ReadLine());

            Console.Write("Número de colunas: ");
            int colunas = int.Parse(Console.ReadLine());
            for (int l = 0; l < linhas; l++)
            {
                for (int c = 0; c < colunas; c++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
    }
}