using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Produto
{
    public int codigoProduto { get; set; }
    public string descricaoProduto { get; set; } = "";
    public int estoque { get; set; }
}

class EstoqueRoot
{
    public List<Produto> estoque { get; set; } = new List<Produto>();
}

class Movimento
{
    public string id { get; set; } = Guid.NewGuid().ToString();
    public int codigoProduto { get; set; }
    public string tipo { get; set; } = ""; // Entrada ou Saida
    public string descricao { get; set; } = ""; // descrição da movimentação
    public int quantidade { get; set; }
    public DateTime dataHora { get; set; } = DateTime.Now;
    public int saldoApos { get; set; }
}

class MovimentosRoot
{
    public List<Movimento> movimentos { get; set; } = new List<Movimento>();
}

class Program
{
    static string basePath = AppContext.BaseDirectory;
    static string estoqueFile = Path.Combine(basePath, "estoque.json");
    static string movimentosFile = Path.Combine(basePath, "movimentos.json");

    static JsonSerializerOptions jopts = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };

    static void Main()
    {
        Console.WriteLine("App de Movimentações de Estoque\n");

        if (!File.Exists(estoqueFile))
        {
            Console.WriteLine($"Arquivo de estoque não encontrado: {estoqueFile}");
            return;
        }

        var estoqueRoot = JsonSerializer.Deserialize<EstoqueRoot>(File.ReadAllText(estoqueFile), jopts) ?? new EstoqueRoot();
        var movimentosRoot = JsonSerializer.Deserialize<MovimentosRoot>(File.ReadAllText(movimentosFile), jopts) ?? new MovimentosRoot();

        while (true)
        {
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Listar produtos");
            Console.WriteLine("2 - Lançar movimentação (entrada/saída)");
            Console.WriteLine("3 - Ver movimentos gravados");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            var opt = Console.ReadLine();

            if (opt == "0") break;

            if (opt == "1")
            {
                ListarProdutos(estoqueRoot);
            }
            else if (opt == "2")
            {
                LancarMovimentacao(estoqueRoot, movimentosRoot);
                // salvar ambos
                File.WriteAllText(estoqueFile, JsonSerializer.Serialize(estoqueRoot, jopts));
                File.WriteAllText(movimentosFile, JsonSerializer.Serialize(movimentosRoot, jopts));
            }
            else if (opt == "3")
            {
                MostrarMovimentos(movimentosRoot);
            }
            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }

            Console.WriteLine();
        }
    }

    static void ListarProdutos(EstoqueRoot root)
    {
        Console.WriteLine("Produtos no estoque:");
        foreach (var p in root.estoque)
        {
            Console.WriteLine($"Código: {p.codigoProduto} | {p.descricaoProduto} | Qtde: {p.estoque}");
        }
    }

    static void MostrarMovimentos(MovimentosRoot root)
    {
        if (root.movimentos.Count == 0)
        {
            Console.WriteLine("Nenhuma movimentação registrada.");
            return;
        }

        foreach (var m in root.movimentos)
        {
            Console.WriteLine($"ID: {m.id} | Produto: {m.codigoProduto} | Tipo: {m.tipo} | Qtde: {m.quantidade} | Desc: {m.descricao} | Data: {m.dataHora} | Saldo após: {m.saldoApos}");
        }
    }

    static void LancarMovimentacao(EstoqueRoot estoqueRoot, MovimentosRoot movimentosRoot)
    {
        Console.Write("Digite o código do produto: ");
        if (!int.TryParse(Console.ReadLine(), out int codigo))
        {
            Console.WriteLine("Código inválido.");
            return;
        }

        var produto = estoqueRoot.estoque.FirstOrDefault(x => x.codigoProduto == codigo);
        if (produto == null)
        {
            Console.WriteLine("Produto não encontrado.");
            return;
        }

        Console.WriteLine($"Produto: {produto.descricaoProduto} | Estoque atual: {produto.estoque}");

        Console.Write("Tipo (E = Entrada / S = Saída): ");
        var t = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(t)) { Console.WriteLine("Tipo inválido."); return; }
        t = t.Trim().ToUpper();
        string tipo;
        if (t == "E" || t == "ENTRADA") tipo = "Entrada";
        else if (t == "S" || t == "SAIDA" || t == "SAÍDA") tipo = "Saida";
        else { Console.WriteLine("Tipo inválido."); return; }

        Console.Write("Quantidade: ");
        if (!int.TryParse(Console.ReadLine(), out int qte) || qte <= 0)
        {
            Console.WriteLine("Quantidade inválida. Deve ser número inteiro maior que zero.");
            return;
        }

        if (tipo == "Saida" && qte > produto.estoque)
        {
            Console.WriteLine("A saída é maior que o estoque atual. Operação cancelada.");
            return;
        }

        Console.Write("Descrição da movimentação: ");
        var desc = Console.ReadLine() ?? "";

        var mov = new Movimento
        {
            id = Guid.NewGuid().ToString(),
            codigoProduto = produto.codigoProduto,
            tipo = tipo,
            descricao = desc,
            quantidade = qte,
            dataHora = DateTime.Now
        };

        if (tipo == "Entrada") produto.estoque += qte;
        else produto.estoque -= qte;

        mov.saldoApos = produto.estoque;

        movimentosRoot.movimentos.Add(mov);

        Console.WriteLine($"Movimentação registrada. ID: {mov.id}");
        Console.WriteLine($"Saldo final do produto {produto.codigoProduto} - {produto.descricaoProduto}: {produto.estoque}");
    }
}
