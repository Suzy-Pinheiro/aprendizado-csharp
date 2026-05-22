namespace Curso_Aulas
{
	public class EstruturasCondicionais
	{
		public static void Executar()
		{
			Console.WriteLine("Tomam decisões com base em condições (if, else).");
			Console.WriteLine("Digite um número: \nSe o valor digitado for maior ou menor que 10 ele identificará.");
			int n1 = Convert.ToInt32(Console.ReadLine());
			if (n1 >= 10)
				Console.WriteLine("É maior que 10");
			else
				Console.WriteLine("É menor que 10");

		}

	}
}
