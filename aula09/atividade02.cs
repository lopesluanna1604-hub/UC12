int dia;
Console.WriteLine("Dia da semana (1 a 7): ");
dia = int.Parse(Console.ReadLine());
switch (dia)
{
    case 1:
        Console.WriteLine("Domingo");
        break;
    case 2:
        Console.WriteLine("Segunda-feira");
        break;


default:
        Console.WriteLine("Dia da semana inválido");
        break;
}