namespace Curso_Aulas
{
	public class Aritmeticos
	{
		public static void Executar()
		{
			Console.WriteLine("Operações básicas com números (soma, subtração...)");
            Console.WriteLine("Digite dois números: ");
			int x1 = Convert.ToInt32(Console.ReadLine());
            int x2 = Convert.ToInt32(Console.ReadLine());

			int soma = x1 + x2;
			int subtracao = x1 - x2;
			int multiplicacao = x1 * x2;


			Console.WriteLine($"Soma: {x1} + {x2} = {soma}");
			Console.WriteLine($"Subtração: {x1} - {x2} = {subtracao}");
			Console.WriteLine($"Multiplicação: {x1} * {x2} = {multiplicacao}");
		}
	}
}