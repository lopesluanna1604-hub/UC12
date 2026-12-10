string nome;
int nascimento, idade;

Console.WriteLine("Seu nome: ");
nome = Console.ReadLine();

Console.Write("Ano de nascimento: ");
nascimento = int.Parse(Console.ReadLine());

idade = 2026 - nascimento;

Console.WriteLine($"Ola {nome}, voce tem {idade} anos em 2026.");