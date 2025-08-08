namespace Lacos
{ 
    public class ContinueWhile {
    public static void main() {
        int i = 0;
        while (i < 5) {
            i++;
            if (i % 2 == 0) {
                continue; // Pula os números pares
            }
            Console.WriteLine("Número: " + i);
        }
    }
}

}





