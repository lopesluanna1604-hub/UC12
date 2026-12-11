double peso, altura, imc;

Console.Write("Peso(kg): ");
peso = double.Parse(Console.ReadLine());

Console.Write("Altura(m): ");
altura = double.Parse(Console.ReadLine());

imc = peso / (altura * altura);

if (imc < 18.5)
{
    Console.WriteLine($"IMC {imc:F1} - abaixo do peso");
}
else if (imc < 25)
{
    Console.WriteLine($"IMC {imc:F1} - peso normal");
}
else if (imc < 30)
{
    Console.WriteLine($"IMC {imc:F1} - sobrepeso");
}
else
{
    Console.WriteLine($"IMC {imc:F1} - obesidade");
}