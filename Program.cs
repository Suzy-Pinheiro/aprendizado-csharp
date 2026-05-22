using Curso_Aulas;

public class Program
{
    public static void Main()
    {

        string opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("===== MENU DE ESTUDOS C# =====");
            Console.WriteLine("1. Aritméticos\n2. Condicionais");
            Console.WriteLine("3. Atribuição\n4. Operadores Relacionais");
            Console.WriteLine("5. Operadores Lógicos\n6. Condicional Switch");
            Console.WriteLine("7. Loop While\n8. Loop For");
            Console.WriteLine("9. Estrutura Arrays\n10. Estrutura de Repeticao - Foreach");
            Console.WriteLine("11. Estrutura Listas\n12. Trabalhando com Arquivos");

            Console.Write("\nEscolha uma opção: ");
            opcao = Console.ReadLine();


            Console.Clear();

            switch (opcao)
            {
                case "1":
                    Aritmeticos.Executar();
                    break;

                case "2":
                    EstruturasCondicionais.Executar();
                    break;

                case "3":
                    Atribuicao.Executar();
                    break;

                case "4":
                    Operadores_Relacionais.Executar();
                    break;

                case "5":
                    OperadoresLogicos.Executar();
                    break;

                case "6":
                    CondicionalSwitch.Executar();
                    break;

                case "7":
                    LoopWhile.Executar();
                    break;

                case "8":
                    LoopFor.Executar();
                    break;

                case "9":
                    EstruturaArrays.Executar();
                    break;

                case "10":
                    EstruturaRepeticaoForeach.Executar();
                    break;

                case "11":
                    EstruturaListas.Executar();
                    break;

                case "12":
                    TrabalhandoArquivos_Files_.Executar();
                    break;

                case "0":
                    Console.WriteLine("Encerrando...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (opcao != "0")
            {
                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        }
        while (opcao != "0");
    }
}