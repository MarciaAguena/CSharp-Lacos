namespace Lacos
{
    public class BreakDoWhile {
    public static void main() {
        int i = 1;
        do {
            Console.WriteLine("i: " + i);
            if (i == 3) {
                break; // Sai do loop quando i == 3
            }
            i++;
        } while (i <= 5);
        Console.WriteLine("Loop finalizado!");
    }
}
}