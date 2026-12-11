int n, soma = 0;

Console.Write("N: ");
n = int.Parse(Console.ReadLine());

for (int i= 1; i<= n; i++)
{
    soma = soma + i;
}

Console.WriteLine($"soma de 1 ate {n}: {soma}");