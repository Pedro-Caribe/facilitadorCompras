using App.Core.Model;
using System.Text.RegularExpressions;

string path = "listaDeCompras.csv"; 
List<ProdutoModel> produtoList = new();

try
{
    StreamReader streamReader = new StreamReader(path);
    string? line = streamReader.ReadLine(); 

    while (line != null)
    {
        line = streamReader.ReadLine();
        ProdutoModel? produtoModel = ProdutoModel.ConvertCsvTextLineToModel(line);
        if (produtoModel != null)
        {
            produtoList.Add(produtoModel);
        }
    }

    streamReader.Close();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Dictionary<string, MercadoModel> mercadoDictionary = new();

foreach (ProdutoModel produto in produtoList)
{
    if (mercadoDictionary.ContainsKey(produto.MercadoNome) == false)
    {
        mercadoDictionary.Add(produto.MercadoNome, new MercadoModel()
        {
            Nome = produto.MercadoNome
        });
    }

    MercadoModel mercadoModel = mercadoDictionary[produto.MercadoNome];

    // Correção: comparar produtos pelo EAN (não pelo nome do mercado)
    ProdutoModel produtoSelecionado = ComparadorProdutoMercadoModel.ProdutoComMenorPreco(produtoList, produto.Ean);

    if (produtoSelecionado.MercadoNome.Equals(mercadoModel.Nome))
    {
        mercadoModel.ProdutoList.Add(produtoSelecionado);
    }
}

// Gera os arquivos de lista de compras
foreach (MercadoModel mercadoModel in mercadoDictionary.Values)
{
    string nomeArquivo = Regex.Replace(mercadoModel.Nome, "[^A-Za-z0-9]", "_");
    StreamWriter streamWriter = new StreamWriter($"ListadeCompras\\{nomeArquivo}.txt");

    foreach (ProdutoModel produto in mercadoModel.ProdutoList)
    {
        streamWriter.WriteLine($"Produto: {produto.Nome} custa R$ {produto.Preco} ({produto.UnidadeDeVendas})");
    }

    streamWriter.Flush();
    streamWriter.Close();
}

Console.WriteLine("Listas de compras geradas com sucesso!");
