namespace Lacos
{
    public class Aninhado_TrianguloDeNumeros {
        /*
        Esse programa gera um quadrado preenchido com números sequenciais
        */
        public static void main() {
            Console.Write("Número de linhas: ");
                int linhas = int.Parse(Console.ReadLine());

            int i = 1;
            for (int l=0;l<linhas;l++){
                for (int c=0;c<l;c++){
                        Console.Write(string.Format("{0:D3}", i) + " ");  // Saída: "005 "
                    i++;
                }
                Console.WriteLine();
            }
        }
    }
}