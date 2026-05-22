namespace Curso_Aulas;
public class Atribuicao
{
	public static void Executar()
	{

		Console.WriteLine("===ATRIBUICAO===");
		Console.WriteLine("Usados para definir ou alterar valores de variáveis.");

		Console.WriteLine("Digite um número: ");
		int x = Convert.ToInt32(Console.ReadLine());
		Console.WriteLine($"\nValor: {x}");

        x++; //x = x + 1
		Console.WriteLine($"Mais 1: {x}");

		x--; //x = x - 1
		Console.WriteLine($"Menos 1: {x}");

		x += 10;
		Console.WriteLine($"Mais 10: {x}");

		x -= 10;
		Console.WriteLine($"Menos 10: {x}");

		Console.WriteLine("OBS: As operações são executadas de forma sequencial, portanto cada alteração considera " +
			"o valor atualizado da variável, e não o valor inicial informado.");

	}
}

