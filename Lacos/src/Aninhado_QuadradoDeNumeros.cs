namespace Lacos
{
    public class Aninhado_QuadradoDeNumeros
    {
        public static void main()
        {
            Console.Write("Número de linhas: ");
            int linhas = int.Parse(Console.ReadLine());
            Console.Write("Número de colunas: ");
            int colunas = int.Parse(Console.ReadLine());
            int i = 1;
            for (int l = 0; l < linhas; l++)
            {
                for (int c = 0; c < colunas; c++)
                {
                    Console.Write(string.Format("{0:D3}", i) + " ");  // Saída: "005 "
                    i++;
                }
                Console.WriteLine();
            }
        }
    }
}