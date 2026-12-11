double conta, total, porpessoa;
int pessoas;

Console.Write("Valor da conta: ");
conta = double.Parse(Console.ReadLine());

Console.Write("numero pessoas: ");
pessoas = int.Parse(Console.ReadLine());

total = conta + (conta *10 / 100);
porpessoa = total / pessoas;

Console.WriteLine ($"Total com 10%: {total}");
Console.WriteLine ($"cada pessoa paga: {porpessoa}");
