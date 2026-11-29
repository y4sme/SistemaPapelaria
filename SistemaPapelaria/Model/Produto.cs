namespace SistemaPapelaria.Model
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string CodigoBarras { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoVenda { get; set; }
        public int EstoqueMinimo { get; set; }
        public int IdCategoria { get; set; }
        public string NomeCategoria { get; set; }
        public int QuantidadeAtual { get; set; }
        public bool Ativo { get; set; }

        public override string ToString()
        {
            return Nome;
        }
    }
}