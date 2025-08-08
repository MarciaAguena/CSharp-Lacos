using System;

public class DoWhileExemplo1
{
    public static void main()
    {
        // Lê números até ser digitado zero
        int numero;
        do
        {
            Console.Write("Digite um número: ");
            numero = int.Parse(Console.ReadLine());
        } while (numero != 0);
        
        Console.WriteLine("Fim do Laço");
    }
}