namespace Lacos
{
    using System;

    public class DoWhileExemplo2
    {
        public static void main()
        {
            //Escreve os números de 0 até 9
            int numero = 0;
            do
            {
                Console.WriteLine(numero);
                numero += 1;
            } while (numero < 10);
            Console.WriteLine("Fim do Laço");
        }
    }
}