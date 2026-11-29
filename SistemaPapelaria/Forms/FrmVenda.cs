using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmVenda : Form
    {
        private readonly ClienteDAO _clienteDAO;
        private readonly ProdutoDAO _produtoDAO;
        private readonly VendaDAO _vendaDAO;
        private readonly PromocaoDAO _promocaoDAO;
        private readonly int _idUsuarioLogado;
        private readonly List<ItemVenda> _carrinho;

        public FrmVenda(int idUsuarioLogado = 0)
        {
            InitializeComponent();
            _clienteDAO = new ClienteDAO();
            _produtoDAO = new ProdutoDAO();
            _vendaDAO = new VendaDAO();
            _promocaoDAO = new PromocaoDAO();
            _idUsuarioLogado = idUsuarioLogado;
            _carrinho = new List<ItemVenda>();
        }

        private void FrmVenda_Load(object sender, EventArgs e)
        {
            if (cboFormaPagamento.Items.Count > 0)
            {
                cboFormaPagamento.SelectedIndex = 0; // DINHEIRO
            }

            CarregarClientes();
            CarregarProdutos();
            AtualizarGradeItens();
        }

        private void CarregarClientes()
        {
            try
            {
                List<Cliente> clientes = _clienteDAO.Listar();
                cboCliente.DataSource = null;
                cboCliente.DataSource = clientes;
                cboCliente.DisplayMember = "Nome";
                cboCliente.ValueMember = "IdCliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                List<Produto> produtos = _produtoDAO.Listar();
                cboProduto.DataSource = null;
                cboProduto.DataSource = produtos;
                cboProduto.DisplayMember = "Nome";
                cboProduto.ValueMember = "IdProduto";

                AtualizarInfoProdutoSelecionado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalcularPrecoComPromocao(Produto prod, out decimal percentualDesconto)
        {
            percentualDesconto = 0m;
            if (prod == null)
            {
                return 0m;
            }

            try
            {
                percentualDesconto = _promocaoDAO.ObterPercentualDescontoAtivo(prod.IdProduto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aviso ao verificar promoção:\n" + ex.Message, "Promoção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                percentualDesconto = 0m;
            }

            if (percentualDesconto > 0m)
            {
                return Math.Round(prod.PrecoVenda * (1m - (percentualDesconto / 100m)), 2);
            }

            return prod.PrecoVenda;
        }

        private void AtualizarInfoProdutoSelecionado()
        {
            Produto prod = cboProduto.SelectedItem as Produto;
            if (prod != null)
            {
                CultureInfo ptBr = new CultureInfo("pt-BR");
                decimal desconto;
                decimal precoFinal = CalcularPrecoComPromocao(prod, out desconto);

                txtEstoqueDisp.Text = prod.QuantidadeAtual.ToString();

                if (desconto > 0m)
                {
                    txtPrecoUnit.Text = precoFinal.ToString("C2", ptBr) + " (-" + desconto.ToString("0.##") + "% promo)";
                }
                else
                {
                    txtPrecoUnit.Text = precoFinal.ToString("C2", ptBr);
                }
            }
            else
            {
                txtEstoqueDisp.Text = "0";
                txtPrecoUnit.Text = "R$ 0,00";
            }
        }

        private void cboProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarInfoProdutoSelecionado();
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            Produto prod = cboProduto.SelectedItem as Produto;
            if (prod == null)
            {
                MessageBox.Show("Selecione um produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qtdDesejada = Convert.ToInt32(numQuantidade.Value);
            if (qtdDesejada <= 0)
            {
                MessageBox.Show("A quantidade deve ser maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ItemVenda existente = null;
            foreach (ItemVenda item in _carrinho)
            {
                if (item.IdProduto == prod.IdProduto)
                {
                    existente = item;
                    break;
                }
            }

            int qtdTotalNoCarrinho = qtdDesejada + (existente != null ? existente.Quantidade : 0);
            if (qtdTotalNoCarrinho > prod.QuantidadeAtual)
            {
                MessageBox.Show(
                    "Quantidade solicitada (" + qtdTotalNoCarrinho + ") maior que o estoque disponível (" + prod.QuantidadeAtual + ").",
                    "Estoque insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal desconto;
            decimal precoFinal = CalcularPrecoComPromocao(prod, out desconto);

            if (existente != null)
            {
                existente.Quantidade += qtdDesejada;
                existente.PrecoUnitario = precoFinal;
            }
            else
            {
                _carrinho.Add(new ItemVenda
                {
                    IdProduto = prod.IdProduto,
                    NomeProduto = prod.Nome,
                    Quantidade = qtdDesejada,
                    PrecoUnitario = precoFinal
                });
            }

            numQuantidade.Value = 1;
            AtualizarGradeItens();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.CurrentRow == null)
            {
                MessageBox.Show("Selecione um item na lista para remover.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ItemVenda selecionado = dgvItens.CurrentRow.DataBoundItem as ItemVenda;
            if (selecionado != null)
            {
                _carrinho.Remove(selecionado);
                AtualizarGradeItens();
            }
        }

        private void AtualizarGradeItens()
        {
            List<ItemVenda> exibicao = new List<ItemVenda>(_carrinho);
            dgvItens.DataSource = null;
            dgvItens.DataSource = exibicao;

            if (dgvItens.Columns["IdProduto"] != null)
            {
                dgvItens.Columns["IdProduto"].HeaderText = "Cód.";
                dgvItens.Columns["IdProduto"].FillWeight = 45;
            }
            if (dgvItens.Columns["NomeProduto"] != null)
            {
                dgvItens.Columns["NomeProduto"].HeaderText = "Produto";
                dgvItens.Columns["NomeProduto"].FillWeight = 180;
            }
            if (dgvItens.Columns["Quantidade"] != null)
            {
                dgvItens.Columns["Quantidade"].HeaderText = "Qtd";
                dgvItens.Columns["Quantidade"].FillWeight = 55;
            }
            if (dgvItens.Columns["PrecoUnitario"] != null)
            {
                dgvItens.Columns["PrecoUnitario"].HeaderText = "Preço Unit.";
                dgvItens.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                dgvItens.Columns["PrecoUnitario"].FillWeight = 75;
            }
            if (dgvItens.Columns["Subtotal"] != null)
            {
                dgvItens.Columns["Subtotal"].HeaderText = "Subtotal";
                dgvItens.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
                dgvItens.Columns["Subtotal"].FillWeight = 75;
            }
            if (dgvItens.Columns["IdItemVenda"] != null) dgvItens.Columns["IdItemVenda"].Visible = false;
            if (dgvItens.Columns["IdVenda"] != null) dgvItens.Columns["IdVenda"].Visible = false;

            decimal total = 0;
            foreach (ItemVenda item in _carrinho)
            {
                total += item.Subtotal;
            }

            lblTotal.Text = "Total da Venda: " + total.ToString("C2", new CultureInfo("pt-BR"));
        }

        private void LimparVenda()
        {
            _carrinho.Clear();
            numQuantidade.Value = 1;
            if (cboFormaPagamento.Items.Count > 0)
            {
                cboFormaPagamento.SelectedIndex = 0;
            }
            CarregarProdutos();
            AtualizarGradeItens();
        }

        private void btnLimparVenda_Click(object sender, EventArgs e)
        {
            LimparVenda();
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            if (_carrinho.Count == 0)
            {
                MessageBox.Show("Adicione ao menos um item antes de finalizar a venda.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboFormaPagamento.SelectedItem == null)
            {
                MessageBox.Show("Selecione a forma de pagamento.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idCliente = 0;
                if (cboCliente.SelectedValue != null && int.TryParse(cboCliente.SelectedValue.ToString(), out int idCliParsed))
                {
                    idCliente = idCliParsed;
                }

                Venda venda = new Venda
                {
                    IdCliente = idCliente,
                    IdUsuario = _idUsuarioLogado,
                    FormaPagamento = cboFormaPagamento.SelectedItem.ToString(),
                    Itens = new List<ItemVenda>(_carrinho)
                };

                int idGerado = _vendaDAO.RegistrarVenda(venda);
                MessageBox.Show("Venda #" + idGerado + " registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparVenda();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao finalizar venda", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}