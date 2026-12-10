//importa a biblioteca de números complexos
using System.Numerics;
 
 //Variaveis que serao ultilizadas no calculo
double a, b, c, delta;
Complex raizDelta, x1, x2;
 
//mostra uma mensagem pedindo para o usuario digitar os valores de a, b e c
Console.WriteLine("Digite as constantes a, b e c, " + "separadas pela tecla ENTER: ");

//le o valor   
a = double.Parse(Console.ReadLine());
 
//verifica se o valor de a é diferente de 0
if (a == 0)
{
   //mostrar que a equacao quadratica nao pode ter a = 0 
    Console.WriteLine("Uma equacao quadratica " + "necessita que o valor de a " + "seja diferente de 0");
    //encerra o programa
    return;
}

//le os valores de b e c 
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

//calcula o valor de delta 
delta = (b * b) - 4 * a * c;
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta);
//calcula a primeira raiz usando a formula de Bhaskara
x1 = (-b + raizDelta) / (2 * a);
//calcula a segunda raiz usando a formula de Bhaskara
x2 = (-b - raizDelta) / (2 * a);

//verifica se o valor de delta é maior ou igual a 0
if (delta >= 0)

{
    //mostra as raizes reais
    Console.WriteLine($"As raizes para {a}, {b} e {c} " + $"sao {x1.Real} e {x2.Real}.");
}
else
{
    //mostra que as raizes sao complexas
    Console.WriteLine("Voce tem duas raizes complexas");
    
    //mostra antes de mostrar as raizes 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    //mostra a primeira raiz complexa
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    //mostra a segunda raiz complexa
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}
 
 