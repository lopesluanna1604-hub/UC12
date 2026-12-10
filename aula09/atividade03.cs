double a, b;
string op;

Console.WriteLine("Primeiro número: ");
a = double.Parse(Console.ReadLine());
Console.Write("Operacao (+-*/): ");
op = Console.ReadLine();
Console.WriteLine("Segundo número: ");
b = double.Parse(Console.ReadLine());

switch (op)
{
    case "+":
     Console.WriteLine($"Resultado: {a + b}");
     break;
    case "-" :
     Console.WriteLine($"Resultado: {a - b}");
     break;
    case "*" :
     Console.WriteLine($"Resultado: {a * b}");
     break;   
}