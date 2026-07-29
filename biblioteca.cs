using System;
using System.Collections.Generic;

class Livro
{
    public int Id;
    public string Nome;
    public string Autor;
    public int Ano;
}

class Program
{
    static List<Livro> biblioteca = new List<Livro>();
    static int proximoId = 1;

    static void Main()
    {
        int opcao;
        do
        {
            opcao = Menu();
            switch (opcao)
            {
                case 1:
                    CadastrarLivro();
                    break;
                case 2:
                    EditarLivro();
                    break;
                case 3:
                    ExcluirLivro();
                    break;
                case 4:
                    VerLivros();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("\nAlgo deu errado!");
                    break;
            }
        }
        while (opcao != 0);

        Console.WriteLine("\nObrigado por usar nossos serviços!");
    }

    static int Menu()
    {
        int erro;
        int opcao = 0; 

        do
        {
            erro = 0;
            Console.WriteLine("\n| Biblioteca Sensação |\n O que deseja fazer?\n\n Digite\n [ 1 ] Para cadastrar um livro\n [ 2 ] Para editar um livro\n [ 3 ] Para excluir um livro\n [ 4 ] Para ver livros cadastrados\n [ 0 ] Sair");

            try
            {
                opcao = int.Parse(Console.ReadLine());
                if (opcao < 0 || opcao > 4)
                {
                    Console.WriteLine("\nOpção inválida! Escolha um número entre 0 e 4.");
                    erro = 1;
                }
            }
            catch
            {
                Console.WriteLine("\nAção não encontrada! Por favor, digite um número válido!");
                erro = 1;
            }

        }
        while (erro == 1);

        return opcao;
    }

    static void CadastrarLivro()
    {
        Livro livro = new Livro();

        Console.WriteLine("\nDigite o nome do livro: ");
        livro.Nome = Console.ReadLine();

        Console.WriteLine("\nDigite o ano de lançamento: ");
        livro.Ano = int.Parse(Console.ReadLine());

        Console.WriteLine("\nDigite o autor do livro: ");
        livro.Autor = Console.ReadLine();

        livro.Id = proximoId;

        biblioteca.Add(livro);

        proximoId++;

        Console.WriteLine("\nLivro cadastrado com sucesso!");
    }

    static void EditarLivro()
    {
        Console.WriteLine("\nDigite o Id do livro que deseja editar: ");
        int id = int.Parse(Console.ReadLine());

        foreach (Livro livro in biblioteca)
        {
            if (livro.Id == id)
            {
                Console.WriteLine("\nDigite o novo nome do livro: ");
                livro.Nome = Console.ReadLine();

                Console.WriteLine("\nDigite o novo ano de lançamento: ");
                livro.Ano = int.Parse(Console.ReadLine());

                Console.WriteLine("\nDigite o novo autor do livro: ");
                livro.Autor = Console.ReadLine();

                Console.WriteLine("\nLivro atualizado com sucesso!");
                return;
            }
        }

        Console.WriteLine("\nLivro não encontrado!");
    }

    static void ExcluirLivro()
    {
        Console.WriteLine("\nDigite o Id do livro que deseja excluir: ");
        int id = int.Parse(Console.ReadLine());

        Livro livroParaRemover = null;

        foreach (Livro livro in biblioteca)
        {
            if (livro.Id == id)
            {
                livroParaRemover = livro;
                break;
            }
        }

        if (livroParaRemover != null)
        {
            biblioteca.Remove(livroParaRemover); 
            Console.WriteLine("\nLivro excluido com sucesso!");
        }
        else
        {
            Console.WriteLine("\nLivro não encontrado!");
        }
    }

    static void VerLivros()
    {
        if (biblioteca.Count == 0)
        {
            Console.WriteLine("\nNenhum livro cadastrado na biblioteca.");
            return;
        }

        int contador = 1;
        foreach (Livro livro in biblioteca)
        {
            Console.WriteLine("\nLivro n°: " + contador);
            Console.WriteLine("Nome: " + livro.Nome);
            Console.WriteLine("Ano: " + livro.Ano);
            Console.WriteLine("Autor: " + livro.Autor);
            Console.WriteLine("Id: " + livro.Id); 
            
            contador++;
        }
    }
}