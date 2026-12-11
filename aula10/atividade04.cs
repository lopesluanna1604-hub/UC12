int opcao;

do
{
    Console.WriteLine("\n1 - converter celsius para fahrenheit");
    Console.WriteLine("2 - tabuada");
    Console.WriteLine("3 - maior de dois numeros");
    Console.WriteLine("0 - sair");

    Console.Write("opcao: ")
    opcao = int.Parse(Console.ReadLine());

    switch(opcao)
    {
        case 1:
        Console.Write("Temperatura em Celsius: ");
        double celsius = double.Parse(Console.ReadLine());

        double fahrenheit = celsius * 1.8 + 32;

        Console.WriteLine($"{celsius:F0} C = {fahrenheit:F0} F");
        break;

        case 2:
        Console.Write("Digiti um numero: ");
        int numero = int.Parse(Console.ReadLine());

        for (int i=1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
            break;

            case 3:
            Console.Write("Primeiro numero: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Segundo numero: ");
            double n2 = double.Parse(Console.ReadLine());

            if (n1>n2)
            Console.WriteLine
    }
}