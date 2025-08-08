namespace Lacos
{
    public class ForUnicaVariavel {
        public static void main()
        {
            //Tradicional, inicia em 0, incrementa de 1 em 1 até chegar a 10
            Console.WriteLine("Exemplo 1:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine("Fim");

            //Se for utilizar o contador após o término do laço, ele precisa ser declarado fora
            Console.WriteLine("Exemplo 2:");
            int j;
            for (j = 0; j < 10; j++)
            {
                Console.Write(j + " ");
            }
            Console.WriteLine("Fim: " + j);

            //É possível suprimir parte do laço, mas é pouco utilizado
            Console.WriteLine("Exemplo 3:");
            int l = 0; //mas precisa inicializar a variável
            for (; l < 3;)
            {
                Console.Write(l);
                l++;
            }
            Console.WriteLine("Fim:" + l);

        }
    }
}