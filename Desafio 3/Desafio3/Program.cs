using System;

Console.WriteLine("=== Calculadora de Juros com Multa Diária ===\n");

Console.Write("Digite o valor da dívida: R$ ");
if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
{
	Console.WriteLine("Valor inválido!");
	return;
}

Console.Write("Digite a data de vencimento (dd/MM/yyyy): ");
if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataVencimento))
{
	Console.WriteLine("Data inválida!");
	return;
}

DateTime dataHoje = DateTime.Now;

if (dataHoje < dataVencimento)
{
	Console.WriteLine("\nA dívida ainda não venceu.");
	Console.WriteLine($"Valor devido: R$ {valor:F2}");
	return;
}

int diasAtraso = (dataHoje - dataVencimento).Days;

decimal taxaMulta = 0.025m;

decimal juros = valor * taxaMulta * diasAtraso;

decimal valorTotal = valor + juros;

Console.WriteLine("\n=== RESULTADO ===");
Console.WriteLine($"Valor original: R$ {valor:F2}");
Console.WriteLine($"Data de vencimento: {dataVencimento:dd/MM/yyyy}");
Console.WriteLine($"Data de hoje: {dataHoje:dd/MM/yyyy}");
Console.WriteLine($"Dias em atraso: {diasAtraso}");
Console.WriteLine($"Taxa de multa: {taxaMulta * 100}% ao dia");
Console.WriteLine($"Juros calculados: R$ {juros:F2}");
Console.WriteLine($"Valor total a pagar: R$ {valorTotal:F2}");
