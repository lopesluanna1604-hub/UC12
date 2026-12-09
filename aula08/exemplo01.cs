using System.Reflection;

string nome;
int idade;

Console.WriteLine("Digite seu nome e sua idade apertando Enter: ");

nome = Console.ReadLine();
idade = int.Parse(Console.ReadLine());

Console.WriteLine($"Seu nome é {nome} e sua idade é {idade} anos.");
