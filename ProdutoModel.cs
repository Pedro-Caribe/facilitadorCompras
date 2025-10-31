using System;

namespace App.Core.Model
{
    public class ProdutoModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string UnidadeDeVendas { get; set; } = string.Empty;
        public double Preco { get; set; } = 0;
        public string MercadoNome { get; set; } = string.Empty;

        public static ProdutoModel? ConvertCsvTextLineToModel(string? text)
        {
            if (text == null) return null;

            string[] parts = text.Split(';');
            if (parts.Length < 6)
            {
                Console.WriteLine(text + " : " + parts.Length);
                return null;
            }

            ProdutoModel model = new();

            model.Nome = parts[0];
            model.Ean = parts[1];
            model.Categoria = parts[2];
            model.UnidadeDeVendas = parts[3];
            model.MercadoNome = parts[4];
            model.Preco = double.Parse(parts[5]);

            return model;
        }
    }
}
