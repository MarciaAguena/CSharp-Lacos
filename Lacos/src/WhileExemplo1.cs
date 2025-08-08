namespace Lacos
{
    using System;
    public class WhileExemplo1
    {

        public static void main()
        {
            int numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                Console.Write("Digite um número (0 para sair): ");
                numero = int.Parse(Console.ReadLine());

            } while (numero != 0);

            Console.WriteLine("Fim do Laço1");
        }
    }
}