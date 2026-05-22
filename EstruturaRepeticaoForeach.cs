namespace Curso_Aulas
{
    public class EstruturaRepeticaoForeach
    {
        public static void Executar()
        {
            //COLECOES (LISTAS)
            Console.WriteLine("O foreach percorre todos os elementos da lista automaticamente, um por vez");

            List<int> lista1 = new List<int>()
            { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

                //para cada item da lista
                foreach (int n1 in lista1)
                {
                    Console.WriteLine(n1);
                }
            
        }
    }
}
