double a, b, c, delta, x1, x2;

Console.WriteLine("Digite as constantes a, b e c, separadas pela tecla enter: ");
a = double.Parse(Console.ReadLine());

if (a == 0)
{
    Console.WriteLine("Uma equação quadratica necessita que o valor de a seja diferente de 0.");
    return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

delta = (b * b) - (4 * a * c);

if (delta < 0)
{
    Console.WriteLine("As raizes para {a}, {b} e {c} são {x1} e {x2}.");
    return;

}

x1 = (-b + Math.Sqrt(delta)) / (2 * a);
x2 = (-b - Math.Sqrt(delta)) / (2 * a);

Console.WriteLine($"As raizes para {a}, {b} e {c} são {x1} e {x2}");

