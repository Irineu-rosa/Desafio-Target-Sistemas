using System;
using System.IO;
using System.Text.Json;
using System.Globalization;
using System.Collections.Generic;
class Venda
{
    public string? vendedor { get; set; }
    public decimal valor { get; set; }
}

class VendasRoot
{
    public List<Venda>? vendas { get; set; }
}

class ComissaoProgram
{
    static void Main()
    {
        try
        {
            var file = "vendas.json";
            if (!File.Exists(file))
            {
                Console.WriteLine($"Arquivo '{file}' não encontrado. Coloque-o na mesma pasta do executável.");
                return;
            }

            var json = File.ReadAllText(file);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var root = JsonSerializer.Deserialize<VendasRoot>(json, options);

            if (root?.vendas == null || root.vendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda encontrada no arquivo JSON.");
                return;
            }

            var culture = new CultureInfo("pt-BR");
            var commissions = new Dictionary<string, decimal>();
            var totalsales = new Dictionary<string, decimal>();
            var counts = new Dictionary<string, int>();

            foreach (var v in root.vendas)
            {
                if (string.IsNullOrWhiteSpace(v.vendedor)) continue;
                if (!commissions.ContainsKey(v.vendedor))
                {
                    commissions[v.vendedor] = 0m;
                    totalsales[v.vendedor] = 0m;
                    counts[v.vendedor] = 0;
                }

                totalsales[v.vendedor] += v.valor;
                counts[v.vendedor]++;

                decimal rate = v.valor < 100m ? 0m : (v.valor < 500m ? 0.01m : 0.05m);
                decimal com = Math.Round(v.valor * rate, 2, MidpointRounding.AwayFromZero);
                commissions[v.vendedor] += com;
            }

            Console.WriteLine("Comissões por vendedor:");
            Console.WriteLine(new string('-', 60));
            foreach (var vendedor in commissions.Keys)
            {
                Console.WriteLine($"{vendedor} - Vendas: {counts[vendedor]} - Total Vendas: {totalsales[vendedor].ToString("C", culture)} - Comissão: {commissions[vendedor].ToString("C", culture)}");
            }
            Console.WriteLine(new string('-', 60));

            decimal grandTotalSales = 0m, grandTotalCommission = 0m;
            foreach (var v in totalsales.Values) grandTotalSales += v;
            foreach (var c in commissions.Values) grandTotalCommission += c;

            Console.WriteLine($"Total Geral Vendas: {grandTotalSales.ToString("C", culture)}");
            Console.WriteLine($"Total Geral Comissão: {grandTotalCommission.ToString("C", culture)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocorreu um erro: " + ex.Message);
        }
    }
}
