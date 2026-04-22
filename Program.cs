
double salario, fgts;
Console.WriteLine("Salário Bruto");

Console.Write("Salário (R$)..:");
salario = Convert.ToDouble(Console.ReadLine());

fgts = (salario * 0.08);

Console.WriteLine($"R${fgts}");