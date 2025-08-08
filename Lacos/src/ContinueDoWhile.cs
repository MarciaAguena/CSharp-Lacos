namespace Lacos
{
public class ContinueDoWhile {
    public static void main() {
        int i = 0;
        do {
            i++;
            if (i == 4) {
                continue; // Pula o número 4
            }
            Console.WriteLine("Número: " + i);
        } while (i < 5);
    }
}

}