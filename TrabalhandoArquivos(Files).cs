using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Curso_Aulas

{
    public class TrabalhandoArquivos_Files_
    {
        public static void Executar()
        {
            //1.Criar arquivo

            string conteudo = "Hello World!";

            System.IO.File.WriteAllText("File2.txt", conteudo);

            Console.WriteLine("Arquivo criado com sucesso!");

            //2.Criar arquivo em local específico
            string caminho2 = @"C:\Users\suzy.pinheiro\Documents\Plano de Carreira\C# .NET\Curso_Aulas\fileName.txt";
            string conteudo2 = "Hello World";
            File.WriteAllText(caminho2, conteudo2);

            Console.WriteLine("Arquivo World criado com sucesso!");


            //3.Criar arquivo com outra extensão
            string caminho3 = @"C:\Users\suzy.pinheiro\Documents\Plano de Carreira\C# .NET\Curso_Aulas\";
            string fileName3 = "myDocument.Doc";
            string conteudo3 = "Hello World";
            string fileCaminho3 = caminho3 + fileName3;

            File.WriteAllText(fileCaminho3, conteudo);

            Console.WriteLine("Arquivo Word criado com sucesso!");

            //4.Inserir texto(paragrafo) em um arquivo
            string caminho4 = @"C:\Users\suzy.pinheiro\Documents\Plano de Carreira\C# .NET\Curso_Aulas\";
            string fileName4 = "myDocument.Doc";

            string fileCaminho4 = caminho4 + fileName4;
            string adicionarConteudo4 = "Curso de C# e .NET";

            File.AppendAllText(fileCaminho4, adicionarConteudo4);

            Console.WriteLine("Arquivo atualizado com sucesso!");

            //5.Ler arquivo
            string fileConteudo5 = File.ReadAllText(fileCaminho4);

            Console.WriteLine("Conteúdo do arquivo: " + adicionarConteudo4);

            //6.Ler arquivo modificado no proprio documento

            string caminho = @"C:\Users\suzy.pinheiro\Documents\Plano de Carreira\C# .NET\Curso_Aulas\";
            string fileName = "myDocument.Doc";
            string fileCaminho = caminho + fileName;

            string fileConteudo = File.ReadAllText(fileCaminho);

            Console.WriteLine(fileConteudo);

        }
    }
}
