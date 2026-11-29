using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmProdutos : Form
    {
        private readonly ProdutoDAO _produtoDAO;
        private readonly CategoriaDAO _categoriaDAO;
        private bool _carregandoFiltros;

        public FrmProdutos()
        {
            InitializeComponent();
            _produtoDAO = new ProdutoDAO();
            _categoriaDAO = new CategoriaDAO();
        }

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
            CarregarProdutos();
        }

        private void CarregarCategorias()
        {
            try
            {
                List<Categoria> categorias = _categoriaDAO.Listar();

                cboCategoria.DataSource = null;
                cboCategoria.DataSource = categorias;
                cboCategoria.DisplayMember = "Nome";
                cboCategoria.ValueMember = "IdCategoria";

                _carregandoFiltros = true;
                List<Categoria> filtroCategorias = new List<Categoria>();
                filtroCategorias.Add(new Categoria { IdCategoria = 0, Nome = "Todas as Categorias" });
                filtroCategorias.AddRange(categorias);

                cboFiltroCategoria.DataSource = null;
                cboFiltroCategoria.DataSource = filtroCategorias;
                cboFiltroCategoria.DisplayMember = "Nome";
                cboFiltroCategoria.ValueMember = "IdCategoria";
                _carregandoFiltros = false;
            }
            catch (Exception ex)
            {
                _carregandoFiltros = false;
                MessageBox.Show("Erro ao carregar categorias:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObterIdCategoriaFiltro()
        {
            if (cboFiltroCategoria.SelectedValue != null && int.TryParse(cboFiltroCategoria.SelectedValue.ToString(), out int idCat))
            {
                return idCat;
            }
            return 0;
        }

        private void CarregarProdutos(string filtro = "")
        {
            try
            {
                int idCatFiltro = ObterIdCategoriaFiltro();
                List<Produto> lista = _produtoDAO.Listar(filtro, idCatFiltro);

                dgvProdutos.DataSource = null;
                dgvProdutos.DataSource = lista;

                if (dgvProdutos.Columns["IdProduto"] != null)
                {
                    dgvProdutos.Columns["IdProduto"].HeaderText = "Cód.";
                    dgvProdutos.Columns["IdProduto"].FillWeight = 40;
                }
                if (dgvProdutos.Columns["CodigoBarras"] != null)
                {
                    dgvProdutos.Columns["CodigoBarras"].HeaderText = "Cód. Barras";
                    dgvProdutos.Columns["CodigoBarras"].FillWeight = 75;
                }
                if (dgvProdutos.Columns["Nome"] != null)
                {
                    dgvProdutos.Columns["Nome"].HeaderText = "Produto";
                    dgvProdutos.Columns["Nome"].FillWeight = 140;
                }
                if (dgvProdutos.Columns["Descricao"] != null)
                {
                    dgvProdutos.Columns["Descricao"].Visible = false;
                }
                if (dgvProdutos.Columns["NomeCategoria"] != null)
                {
                    dgvProdutos.Columns["NomeCategoria"].HeaderText = "Categoria";
                    dgvProdutos.Columns["NomeCategoria"].FillWeight = 85;
                }
                if (dgvProdutos.Columns["PrecoVenda"] != null)
                {
                    dgvProdutos.Columns["PrecoVenda"].HeaderText = "Preço (R$)";
                    dgvProdutos.Columns["PrecoVenda"].DefaultCellStyle.Format = "C2";
                    dgvProdutos.Columns["PrecoVenda"].FillWeight = 65;
                }
                if (dgvProdutos.Columns["QuantidadeAtual"] != null)
                {
                    dgvProdutos.Columns["QuantidadeAtual"].HeaderText = "Estoque";
                    dgvProdutos.Columns["QuantidadeAtual"].FillWeight = 55;
                }
                if (dgvProdutos.Columns["EstoqueMinimo"] != null)
                {
                    dgvProdutos.Columns["EstoqueMinimo"].HeaderText = "Est. Mín.";
                    dgvProdutos.Columns["EstoqueMinimo"].FillWeight = 55;
                }
                if (dgvProdutos.Columns["IdCategoria"] != null)
                {
                    dgvProdutos.Columns["IdCategoria"].Visible = false;
                }
                if (dgvProdutos.Columns["Ativo"] != null)
                {
                    dgvProdutos.Columns["Ativo"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtCodigoBarras.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            txtPrecoVenda.Clear();
            numEstoqueMinimo.Value = 5;
            numEstoqueInicial.Value = 0;
            numEstoqueInicial.Enabled = true;

            if (cboCategoria.Items.Count > 0)
            {
                cboCategoria.SelectedIndex = 0;
            }

            txtNome.Focus();
        }

        private bool TentarConverterPreco(string texto, out decimal preco)
        {
            string normalizado = texto.Trim().Replace("R$", "").Trim();

            if (decimal.TryParse(normalizado, NumberStyles.Number, new CultureInfo("pt-BR"), out preco))
            {
                return true;
            }

            if (decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out preco))
            {
                return true;
            }

            preco = 0;
            return false;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome do produto é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            if (cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecione uma categoria.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategoria.Focus();
                return;
            }

            decimal precoVenda;
            if (!TentarConverterPreco(txtPrecoVenda.Text, out precoVenda) || precoVenda < 0)
            {
                MessageBox.Show("Informe um preço de venda válido (ex.: 24,90).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecoVenda.Focus();
                return;
            }

            try
            {
                Produto produto = new Produto
                {
                    CodigoBarras = txtCodigoBarras.Text.Trim(),
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim(),
                    PrecoVenda = precoVenda,
                    EstoqueMinimo = Convert.ToInt32(numEstoqueMinimo.Value),
                    IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue)
                };

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    int estoqueInicial = Convert.ToInt32(numEstoqueInicial.Value);
                    _produtoDAO.Inserir(produto, estoqueInicial);
                    MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    produto.IdProduto = Convert.ToInt32(txtId.Text);
                    _produtoDAO.Atualizar(produto);
                    MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarProdutos(txtPesquisa.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um produto na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir o produto selecionado?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    _produtoDAO.Excluir(id);
                    MessageBox.Show("Produto excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarProdutos(txtPesquisa.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir produto:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProdutos.Rows[e.RowIndex].DataBoundItem is Produto selecionado)
            {
                txtId.Text = selecionado.IdProduto.ToString();
                txtCodigoBarras.Text = selecionado.CodigoBarras;
                txtNome.Text = selecionado.Nome;
                txtDescricao.Text = selecionado.Descricao;
                txtPrecoVenda.Text = selecionado.PrecoVenda.ToString("0.00", new CultureInfo("pt-BR"));
                numEstoqueMinimo.Value = selecionado.EstoqueMinimo;
                numEstoqueInicial.Value = selecionado.QuantidadeAtual;
                numEstoqueInicial.Enabled = false; // ajustes de estoque são feitos no módulo de Estoque/Vendas
                cboCategoria.SelectedValue = selecionado.IdCategoria;
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarProdutos(txtPesquisa.Text);
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarProdutos(txtPesquisa.Text);
        }

        private void cboFiltroCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_carregandoFiltros)
            {
                CarregarProdutos(txtPesquisa.Text);
            }
        }
    }
}