int opcao;
double t;

do
{
    Console.WriteLine("1 - Celsius para Fahrenheit");
    Console.WriteLine("2 - Fahrenheit para Celsius");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Graus Celsius: ");
            t = double.Parse(Console.ReadLine());
            Console.WriteLine($"{t * 1.8 + 32} F");
            break;
        case 2:
            Console.WriteLine("Graus Fahrenheit: ");
            t = double.Parse(Console.ReadLine());
            Console.WriteLine($"{(t - 32) * 5 / 9} C");
            break;
        case 0:
            Console.WriteLine("Ate logo!");
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }

} while (opcao != 0);