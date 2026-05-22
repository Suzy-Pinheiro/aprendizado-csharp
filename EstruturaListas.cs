namespace Curso_Aulas
{
    public class EstruturaListas
    {
        public static void Executar()
        {
            string separador = "----------";
            //declaracao de inicializacao de valores
            List <string> frutas = new List<string>()
            {
                "Maçã",
                "Banana",
                "Uva"
            };

            //acessar os valores

            Console.WriteLine(frutas[2]);
            Console.WriteLine(separador);

            foreach (string str in frutas)
            {
                Console.WriteLine(str);
            }

            //adicionar elementos
            frutas.Add("Pera");
            frutas.Add("Melao");

            Console.WriteLine(separador);

            foreach (string str in frutas)
            {
                Console.WriteLine (str);
            }

            frutas.Remove("Uva");

            Console.WriteLine(separador);

            foreach (string str in frutas)
            {
                Console.WriteLine($"{str}");
            }

            //contagem de elementos
            Console.WriteLine($"Qtd de elementos (frutas): {frutas.Count}");
            Console.WriteLine(separador);
            //modificar elementos

            frutas[3] = "Cacau";

            foreach (string str in frutas)
            {
                Console.WriteLine(str);
            }

            //limpar a lista (apagar dados)
            Console.WriteLine(separador);
            frutas.Clear();

            foreach (string str in frutas)
            {
                Console.WriteLine(str);
            }

            //declarar sem inicializar
            Console.WriteLine(separador);

            List<int> numero = new List<int>();

            numero.Add(10);
            numero.Add(100);
            numero.Add(1000);
            numero.Add(10000);


            foreach (int numeros in numero)
            {
                Console.WriteLine(numeros);
            }

        }
    }
}
