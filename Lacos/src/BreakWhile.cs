namespace Lacos
{
    
public class BreakWhile {
    public static void main() {
        int i = 1;
        while (true) { // Loop infinito
            if (i > 5) {
                break; // Sai do loop quando i for maior que 5
            }
            Console.WriteLine("i: " + i);
            i++;
        }
        Console.WriteLine("Loop finalizado!");
    }
}
}