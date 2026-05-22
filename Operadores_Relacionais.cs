namespace Curso_Aulas;
public class Operadores_Relacionais
{
    public static void Executar()
    {
        Console.WriteLine("Comparam valores (igual, maior, menor, etc.).");
        Console.WriteLine("Digite um valor: ");
        int x = (Convert.ToInt32(Console.ReadLine()));
        Console.WriteLine("Digite outro valor: ");
        int y = (Convert.ToInt32(Console.ReadLine()));

        string result;

		//OPERADORES DE DIFERENÇA

		if (x != y)
		{
			result = x + " é diferente " + y;
		}
		else
		{
			result = x + " é igual de " + y;
		}

		Console.WriteLine(result);

        if (x > y)
        {
            Console.WriteLine(x + " é maior que " + y);
        }
        else
        {
            Console.WriteLine(x + " é menor que " + y);
        }
	}
}
