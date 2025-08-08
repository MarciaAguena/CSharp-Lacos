public class BreakFor {
    public static void main() {
        for (int i = 1; i <= 10; i++) {
            if (i == 5) {
                Console.WriteLine("Interrompendo o loop quando i = " + i);
                break; // Sai do loop
            }
            Console.WriteLine("i: " + i);
        }
        Console.WriteLine("Loop finalizado!");
    }
}



