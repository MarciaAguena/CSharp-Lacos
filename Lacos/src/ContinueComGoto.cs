namespace Lacos
{
    public class ContinueComGoto
    {
        public static void main()
        {
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    if (i == 2 && j == 2)
                    {
                        Console.WriteLine("Pulando iteração do loop externo!");
                        goto externo; // Pula a próxima iteração do loop externo
                    }
                    Console.WriteLine("i: " + i + ", j: " + j);
                }
                externo: // Nome do rótulo
                Console.WriteLine("Continue");
            }

            Console.WriteLine("Loop finalizado!");
        }
    }

}

