double meta, deposito, saldo = 0;
int meses = 0;

Console.Write("Meta: ");
meta = double.Parse(Console.ReadLine());

Console.Write("Deposito mensal: ");
deposito = double.Parse(Console.ReadLine());

while (saldo < meta)
{ 
  saldo = saldo + deposito;
  meses++;

 Console.WriteLine($"Mes {meses} :{saldo}");
}

Console.WriteLine($"Meta em {meses} meses, com {saldo}");