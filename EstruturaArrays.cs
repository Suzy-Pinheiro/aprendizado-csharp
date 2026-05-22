namespace Curso_Aulas
{
    public class EstruturaArrays
    {
        public static void Executar()
        {
            Console.WriteLine("DECLARACAO DE ARRAY");

            //declaracao de array
            string[] frutas = { "Maçã", "Banana", "Caju", "Manga" };

            //acessar valores
            Console.WriteLine(frutas);

            foreach (string fruta in frutas)
            {
                Console.WriteLine(fruta);
            }

            //contagem de indices

            Console.WriteLine($"Qtd Indices: {frutas.Length}");

            //alterar valores
            Console.WriteLine($"Antes da alteração: {frutas[1]}");

            frutas[1] = "Abacaxi";
            Console.WriteLine($"Depois da alteração: {frutas[1]}");

            //declarar valor sem inicializar
            int[] inteiro = new int[3];

            inteiro[0] = 10;
            inteiro[1] = 20;
            inteiro[2] = 30;
            Console.WriteLine(inteiro);

            foreach (int numero in inteiro) 
            
            {
                Console.WriteLine(numero);
            }
        }
    }
}
