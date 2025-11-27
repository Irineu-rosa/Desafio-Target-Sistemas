# Explicação do `Program.cs`

Este arquivo documenta, em português, cada trecho do código presente em `Program.cs` do projeto "Desafio 1". O objetivo é explicar a responsabilidade e o funcionamento de cada parte para facilitar entendimento e manutenção.

## Usings (diretivas de importação)

- `using System;` — fornece classes básicas do .NET (Console, Exception, Math, etc.).
- `using System.IO;` — usada para operações de entrada/saída de arquivos, aqui para `File.ReadAllText` e `File.Exists`.
- `using System.Text.Json;` — fornece APIs para serialização/deserialização JSON (`JsonSerializer`).
- `using System.Globalization;` — usada para `CultureInfo` que formata valores monetários no padrão `pt-BR`.
- `using System.Collections.Generic;` — contém tipos genéricos como `List<T>` e `Dictionary<TKey,TValue>`.

## Classe `Venda`

Trecho:

```csharp
class Venda
{
    public string? vendedor { get; set; }
    public decimal valor { get; set; }
}
```

- Representa um registro de venda do JSON. Tem duas propriedades:
  - `vendedor` (string?): nome do vendedor. Foi declarada como anulável (`string?`) para evitar avisos de compilador caso o JSON não contenha o campo.
  - `valor` (decimal): valor da venda. `decimal` é o tipo recomendado para valores monetários.

## Classe `VendasRoot`

Trecho:

```csharp
class VendasRoot
{
    public List<Venda>? vendas { get; set; }
}
```

- Modelo que corresponde à estrutura raiz do `vendas.json` (o arquivo tem um objeto com a propriedade `vendas` que é uma lista). A lista também é marcada como anulável (`List<Venda>?`) por segurança.

## Classe `ComissaoProgram` e método `Main`

Trecho (estrutura básica):

```csharp
class ComissaoProgram
{
    static void Main()
    {
        try
        {
            // ... lógica do programa ...
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocorreu um erro: " + ex.Message);
        }
    }
}
```

- A aplicação começa pelo `Main`. O corpo principal está dentro de um bloco `try/catch` para capturar erros inesperados e informar o usuário.

## Leitura do arquivo JSON

Trecho:

```csharp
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
```

- Define o nome do arquivo (`vendas.json`) e verifica se ele existe. Se não existir, escreve uma mensagem e encerra.
- Lê todo o conteúdo do arquivo com `File.ReadAllText`.
- Configura `JsonSerializerOptions` com `PropertyNameCaseInsensitive = true` para aceitar nomes com caixa diferente (ex.: `Vendas` / `vendas`).
- Desserializa o JSON para o objeto `VendasRoot`.
- Verifica se a lista `vendas` é nula ou vazia e, em caso afirmativo, avisa e encerra.

## Preparação de estruturas para cálculo

Trecho:

```csharp
var culture = new CultureInfo("pt-BR");
var commissions = new Dictionary<string, decimal>();
var totalsales = new Dictionary<string, decimal>();
var counts = new Dictionary<string, int>();
```

- `culture` define como formatar valores monetários (ex.: `R$ 1.000,00`).
- `commissions` — mapa que acumula a comissão total por vendedor (`nome -> total comissão`).
- `totalsales` — soma dos valores de venda por vendedor (`nome -> soma vendas`).
- `counts` — contador de quantas vendas cada vendedor realizou.

## Loop principal: cálculo de comissão por venda

Trecho:

```csharp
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
```

- Para cada venda (`v`) na lista:
  - Se `vendedor` estiver vazio ou nulo, a venda é ignorada.
  - Inicializa entradas nas três dicionários caso seja a primeira vez que o vendedor aparece.
  - Soma o `valor` à soma total de vendas do vendedor e incrementa o contador.
  - Calcula a taxa (`rate`) usando a regra solicitada:
    - < R$100 => 0%
    - > = R$100 e < R$500 => 1% (0.01)
    - > = R$500 => 5% (0.05)
  - Calcula a comissão (`com`) como `valor * rate` e arredonda para 2 casas com `MidpointRounding.AwayFromZero` (evita empatar .5 para baixo).
  - Acumula a comissão no dicionário `commissions`.

## Impressão dos resultados

Trecho:

```csharp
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
```

- Escreve um cabeçalho e separador.
- Para cada vendedor, escreve: nome, número de vendas, total de vendas formatado como moeda (`ToString("C", culture)`) e total de comissão formatada.
- Calcula os totais gerais somando os valores acumulados nos dicionários `totalsales` e `commissions` e imprime também formatados.

## Tratamento de erros

- O `try/catch` engloba todo o corpo do `Main`. Se ocorrer qualquer exceção (arquivo malformado, problemas de IO, etc.), a aplicação captura e imprime a mensagem de erro para o usuário.

## Observações e possíveis melhorias

- Validação mais rigorosa: atualmente o programa assume que `valor` existe e é um decimal válido no JSON. Poderíamos adicionar validação por venda.
- Relatórios adicionais: exportar para CSV/JSON ou detalhar a comissão por venda (não apenas o total) pode ser útil.
- Configuração: separar as regras de comissão em constantes ou em uma função facilitaria ajustes futuros.
- Internacionalização: `CultureInfo("pt-BR")` está hard-coded; poderíamos tornar configurável.

---

Arquivo de referência: `Program.cs` (localizado na raiz do projeto `Desafio 1`).

Se quiser, eu posso:

- Gerar uma versão alternativa que imprime a comissão por venda;
- Adicionar testes unitários para a função que calcula a comissão;
- Ou produzir um CSV com o detalhamento das comissões.
