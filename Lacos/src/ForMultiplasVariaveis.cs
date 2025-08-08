namespace Lacos
{
    public class ForMultiplasVariaveis {
    public static void main() {
        //Exemplo 1
        Console.WriteLine("Exemplo 1:");
        for(int a=1, b=10; a<=10; a++,b--){
            Console.WriteLine(a + " - " + b);
        }
        //O mesmo efeito mas com apenas 1 variável:
        Console.WriteLine("Exemplo 2:");
        for(int a=1;a<=10;a++){
            Console.WriteLine(a + " - " + (11-a));
        }

        //Exemplo2
        Console.WriteLine("Exemplo 3:");
        for(int a=1, b=10; a*b>0; a++,b--){
            Console.WriteLine(a + " - " + b);
        }
        //O mesmo efeito mas com apenas 1 variável:
        Console.WriteLine("Exemplo 4:");
        for(int a=1; a*(11-a)>0;a++){
            Console.WriteLine(a + " - " + (11-a));
        }
    }
}

}