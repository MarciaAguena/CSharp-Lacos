namespace Lacos
{
    public class BreakXContinue {
    public static void main() {
        for (int i = 1; i <= 5; i++) {
            if (i == 3) {
                break;  // Sai completamente do loop
            }
            Console.WriteLine("Com break: " + i);
        }

        Console.WriteLine("-----");

        for (int i = 1; i <= 5; i++) {
            if (i == 3) {
                continue; // Pula apenas a iteração atual
            }
            Console.WriteLine("Com continue: " + i);
        }
    }
}

}