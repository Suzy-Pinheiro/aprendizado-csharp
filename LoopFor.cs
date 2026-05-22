namespace Curso_Aulas
{
    public class LoopFor
    {
        public static void Executar()
        {
            // Enquanto o laço interno (j) não finaliza sua execução, o laço externo (i) permanece no mesmo ciclo
            Console.WriteLine("Loop com controle de início, condição e incremento. \n O laço j (interno) roda completamente para cada valor de i antes de i incrementar.");

            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 11; j++)
                {
                    Console.WriteLine($"{i}-{j,5}"); // o ",5" defite a qtd de espaços
                }
            }
        }
    }
}
