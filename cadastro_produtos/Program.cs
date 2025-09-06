using System;
using System.Collections.Generic;

class Program
{
    class Produto
    {
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public int Quantidade { get; set; }
    }
    static void Main()
    {
        List<Produto> produtos = new List<Produto>();
        while (true)
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Listar Produtos");
            Console.WriteLine("3 - Sair");
            Console.WriteLine("Escolha uma opção: ");

            string? opcao = Console.ReadLine();
            if (opcao == "1")
            {
                Produto p = new Produto();
                Console.Write("Nome do produto: ");
                string? nome = Console.ReadLine();
                p.Nome = nome ?? "Sem nome";
                Console.Write("Preço do produto: ");
                string? precoTexto = Console.ReadLine();
                p.Preco = double.TryParse(precoTexto, out double preco) ? preco : 0.0;
                Console.Write("Quantidade: ");
                p.Quantidade = int.TryParse(Console.ReadLine(), out int qtd) ? qtd : 0;
                produtos.Add(p);
                Console.WriteLine("Produto cadastrado com sucesso!");
            }
            else if (opcao == "2")
            {
                Console.WriteLine("\n--- Lista de Produtos: ---");
                foreach (var item in produtos)
                {
                    Console.WriteLine($"Nome: {item.Nome}, Preço: {item.Preco}, Quantidade: {item.Quantidade}");
                }
            }
            else if (opcao == "3")
            {
                    Console.WriteLine("Saindo do sistema ...");
                    break;
            }
            else
            {
                Console.WriteLine("Opção inválida, tente novamente.");
            }
             
        }
    }
}
