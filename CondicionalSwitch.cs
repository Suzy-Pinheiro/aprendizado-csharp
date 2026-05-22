namespace Curso_Aulas
{
    public class CondicionalSwitch
    {
        public static void Executar()
        {
            Console.WriteLine("Alternativa ao if para múltiplos casos (ex: case '1': , case '2': ...");
            Console.WriteLine("\nNota: ");
            int nota = Convert.ToInt32(Console.ReadLine());

            switch (nota)
            {
               case 10: 
                   Console.WriteLine("Nota Excelente");
                    break;

                case 9:
                case 8:
                    Console.WriteLine(" Nota Ótima");
                    break; 
                case 7:
                case 6:
                    Console.WriteLine("Nota Regular");
                    break; 
                case 5:
                case 4:
                case 3:
                case 2:
                case 1:
                    Console.WriteLine("Reprovado");
                    break;

                default:
                    Console.WriteLine("Inválido");
                    break;
            }
       }
    }
}
