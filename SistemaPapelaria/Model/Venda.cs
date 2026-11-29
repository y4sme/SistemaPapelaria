using System;
using System.Collections.Generic;

namespace SistemaPapelaria.Model
{
    public class Venda
    {
        public int IdVenda { get; set; }
        public int IdCliente { get; set; }
        public string NomeCliente { get; set; }
        public int IdUsuario { get; set; }
        public string NomeUsuario { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public string FormaPagamento { get; set; }
        public string Status { get; set; }
        public List<ItemVenda> Itens { get; set; }

        public Venda()
        {
            Itens = new List<ItemVenda>();
        }
    }
}