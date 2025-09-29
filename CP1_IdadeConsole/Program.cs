using System;
using System.Globalization;

namespace CP1_IdadeConsole
{

    struct Pessoa
    {
        public string Nome;
        public DateTime DataNascimento;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Calculadora de Idade (Console) ===");
            Pessoa p = new Pessoa();

            Console.Write("Digite o nome completo: ");
            p.Nome = Console.ReadLine()?.Trim() ?? "";

            DateTime data;
            while (true)
            {
                Console.Write("Digite a data de nascimento (formato DD/MM/AAAA): ");
                string input = Console.ReadLine()?.Trim() ?? "";
                if (DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                {
                    p.DataNascimento = data;
                    break;
                }
                else
                {
                    Console.WriteLine("Formato inválido. Use DD/MM/AAAA. Tente novamente.");
                }
            }

            int idade = CalculaIdade(p.DataNascimento, DateTime.Now);
            Console.WriteLine();
            Console.WriteLine($"Nome: {p.Nome}");
            Console.WriteLine($"Data de nascimento: {p.DataNascimento:dd/MM/yyyy}");
            Console.WriteLine($"Idade: {idade} anos");

            if (idade >= 18)
                Console.WriteLine("Você é maior de idade.");
            else
                Console.WriteLine("Você ainda é menor de idade.");

            if (idade >= 18)
                Console.WriteLine("Você pode tirar carteira de habilitação (CNH).");
            else
                Console.WriteLine("Você NÃO pode tirar carteira de habilitação ainda.");

            Console.WriteLine("\nPressione ENTER para encerrar...");
            Console.ReadLine();
        }

        static int CalculaIdade(DateTime nascimento, DateTime hoje)
        {
            int idade = hoje.Year - nascimento.Year;
            if (hoje.Month < nascimento.Month || (hoje.Month == nascimento.Month && hoje.Day < nascimento.Day))
                idade--;
            return idade;
        }
    }
}

