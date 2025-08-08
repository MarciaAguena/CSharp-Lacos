namespace Lacos
{
    public class Break_LimiteMultiplicacao {
    /*
    Esse programa lê um número e diz todas as possíveis multiplicações de 2 números
    de 1 até 10 que geram valores abaixo do número dado:
     */
    public static void main() {
        Console.Write("Número Limite: ");
        int lim = int.Parse(Console.ReadLine());

        for (int x=1;x<=10;x++){
            for (int y=1;y<=10;y++){
                if (x*y<=lim)
                    Console.Write(x + "*" + y + "=" + x*y + "\t");
                else
                    break;
            }
            Console.WriteLine();
        }
    }
}

}