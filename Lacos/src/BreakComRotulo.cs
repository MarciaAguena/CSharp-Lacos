namespace Lacos
{
    public class GotoComRotulo {
        public static void main() {
            for (int i = 1; i <= 3; i++) {
                for (int j = 1; j <= 3; j++) {
                    Console.WriteLine("i: " + i + ", j: " + j);
                    if (i == 2 && j == 2) {
                        Console.WriteLine("Saindo do loop externo!");
                        goto externo; // Sai do loop externo
                    }
                }
            }
            externo: // Rótulo do loop externo
            Console.WriteLine("Loop finalizado!");
        }
    }
}