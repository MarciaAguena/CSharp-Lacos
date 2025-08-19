using System;
namespace Lacos{
    public class RaizQuadrada
    {
        public static void main()
        {
            // Solicita um número ao usuário
            Console.Write("Digite um número: ");
            int numero = int.Parse(Console.ReadLine());

            // Calcula a raiz quadrada e arredonda para cima
            double raizQuadrada = Math.Sqrt(numero);
            int resultado = (int)Math.Ceiling(raizQuadrada);

            // Exibe o resultado
            Console.WriteLine($"A raiz quadrada de {numero} arredondada para cima é: {resultado}");
        }
    }
}