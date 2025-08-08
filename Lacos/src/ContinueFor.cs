namespace Lacos
{
public class ContinueFor {
    public static void main() {
        for (int i = 1; i <= 5; i++) {
            if (i == 3) {
                continue; // Pula o número 3
            }
            Console.WriteLine("Número: " + i);
        }
    }
}

}