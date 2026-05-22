namespace Curso_Aulas
{
    public class LoopWhile
    {
        public static void Executar()
        {
            Console.WriteLine("A contagem é realizada de 1 até 10, pois a condição do laço determina que a execução " +
                "continue enquanto o valor não atingir 11, sendo incrementado de 1 em 1 a cada repetição.");
            int i = 1;

            do
            {
                Console.WriteLine(i);
                i++;
            }
            while (i < 11);
        }
    }
}
