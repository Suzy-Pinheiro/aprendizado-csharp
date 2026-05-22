namespace Curso_Aulas;

public class OperadoresLogicos
{
    public static void Executar()
    {
        bool isLogged = true;
        bool hasAdminAcess = false;

        Console.WriteLine("Combinam condições (&& (e), || (ou), !(negação).");
        Console.WriteLine("\nInformações do usuários:");
        Console.WriteLine($"Usuario logado: {isLogged}");
        Console.WriteLine($"Acesso ao painel de administrador: {hasAdminAcess}");

        //OPERADOR &&
        if (isLogged == true && hasAdminAcess)
        {
            Console.WriteLine("Acesso ao painel e ao administrador concedido");
        }
        else
        {
            Console.WriteLine("Acesso negado!");
        }

        //OPERADOR ||
        if (isLogged == true || hasAdminAcess)
        {
            Console.WriteLine("Acesso ao painel e ao administrador concedido");
        }
        else
        {
            Console.WriteLine("Acesso negado!");
        }

        //OPERADOR DE NEGAÇÃO !

        if (!isLogged)
        {
            Console.WriteLine("Nao logado");
        }
        else
        {
            Console.WriteLine("Logado!");
        }
    }
}
