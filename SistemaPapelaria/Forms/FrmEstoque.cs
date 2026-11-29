using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmEstoque : Form
    {
        private readonly EstoqueDAO _estoqueDAO;
        private readonly ProdutoDAO _produtoDAO;
        private readonly int _idUsuarioLogado;

        public FrmEstoque(int idUsuarioLogado = 0)
        {
            InitializeComponent();
            _estoqueDAO = new EstoqueDAO();
            _produtoDAO = new ProdutoDAO();
            _idUsuarioLogado = idUsuarioLogado;
        }

        private void FrmEstoque_Load(object sender, EventArgs e)
        {
            if (cboTipo.Items.Count > 0)
            {
                cboTipo.SelectedIndex = 0; // ENTRADA
            }

            CarregarProdutosCombo();
            CarregarEstoque();
            CarregarMovimentacoes();
        }

        private void CarregarProdutosCombo()
        {
            try
            {
                List<Produto> produtos = _produtoDAO.Listar();
                cboProduto.DataSource = null;
                cboProduto.DataSource = produtos;
                cboProduto.DisplayMember = "Nome";
                cboProduto.ValueMember = "IdProduto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarEstoque()
        {
            try
            {
                List<Produto> lista = _estoqueDAO.ListarPosicaoEstoque(txtFiltro.Text, chkEstoqueBaixo.Checked);
                dgvEstoque.DataSource = null;
                dgvEstoque.DataSource = lista;

                if (dgvEstoque.Columns["IdProduto"] != null)
                {
                    dgvEstoque.Columns["IdProduto"].HeaderText = "Cód.";
                    dgvEstoque.Columns["IdProduto"].FillWeight = 40;
                }
                if (dgvEstoque.Columns["CodigoBarras"] != null)
                {
                    dgvEstoque.Columns["CodigoBarras"].HeaderText = "Cód. Barras";
                    dgvEstoque.Columns["CodigoBarras"].FillWeight = 75;
                }
                if (dgvEstoque.Columns["Nome"] != null)
                {
                    dgvEstoque.Columns["Nome"].HeaderText = "Produto";
                    dgvEstoque.Columns["Nome"].FillWeight = 150;
                }
                if (dgvEstoque.Columns["NomeCategoria"] != null)
                {
                    dgvEstoque.Columns["NomeCategoria"].HeaderText = "Categoria";
                    dgvEstoque.Columns["NomeCategoria"].FillWeight = 85;
                }
                if (dgvEstoque.Columns["QuantidadeAtual"] != null)
                {
                    dgvEstoque.Columns["QuantidadeAtual"].HeaderText = "Saldo Atual";
                    dgvEstoque.Columns["QuantidadeAtual"].FillWeight = 60;
                }
                if (dgvEstoque.Columns["EstoqueMinimo"] != null)
                {
                    dgvEstoque.Columns["EstoqueMinimo"].HeaderText = "Est. Mín.";
                    dgvEstoque.Columns["EstoqueMinimo"].FillWeight = 55;
                }
                if (dgvEstoque.Columns["PrecoVenda"] != null)
                {
                    dgvEstoque.Columns["PrecoVenda"].HeaderText = "Preço (R$)";
                    dgvEstoque.Columns["PrecoVenda"].DefaultCellStyle.Format = "C2";
                    dgvEstoque.Columns["PrecoVenda"].FillWeight = 65;
                }
                if (dgvEstoque.Columns["Descricao"] != null) dgvEstoque.Columns["Descricao"].Visible = false;
                if (dgvEstoque.Columns["IdCategoria"] != null) dgvEstoque.Columns["IdCategoria"].Visible = false;
                if (dgvEstoque.Columns["Ativo"] != null) dgvEstoque.Columns["Ativo"].Visible = false;

                DestacarEstoqueBaixo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar estoque:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DestacarEstoqueBaixo()
        {
            foreach (DataGridViewRow row in dgvEstoque.Rows)
            {
                Produto prod = row.DataBoundItem as Produto;
                if (prod != null && prod.QuantidadeAtual <= prod.EstoqueMinimo)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                }
            }
        }

        private void CarregarMovimentacoes(int idProdutoFiltro = 0)
        {
            try
            {
                List<MovimentacaoEstoque> lista = _estoqueDAO.ListarMovimentacoes(idProdutoFiltro);
                dgvMovimentacoes.DataSource = null;
                dgvMovimentacoes.DataSource = lista;

                if (dgvMovimentacoes.Columns["IdMovimentacao"] != null)
                {
                    dgvMovimentacoes.Columns["IdMovimentacao"].HeaderText = "Mov.";
                    dgvMovimentacoes.Columns["IdMovimentacao"].FillWeight = 40;
                }
                if (dgvMovimentacoes.Columns["DataMovimentacao"] != null)
                {
                    dgvMovimentacoes.Columns["DataMovimentacao"].HeaderText = "Data / Hora";
                    dgvMovimentacoes.Columns["DataMovimentacao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvMovimentacoes.Columns["DataMovimentacao"].FillWeight = 95;
                }
                if (dgvMovimentacoes.Columns["NomeProduto"] != null)
                {
                    dgvMovimentacoes.Columns["NomeProduto"].HeaderText = "Produto";
                    dgvMovimentacoes.Columns["NomeProduto"].FillWeight = 140;
                }
                if (dgvMovimentacoes.Columns["Tipo"] != null)
                {
                    dgvMovimentacoes.Columns["Tipo"].HeaderText = "Tipo";
                    dgvMovimentacoes.Columns["Tipo"].FillWeight = 55;
                }
                if (dgvMovimentacoes.Columns["Quantidade"] != null)
                {
                    dgvMovimentacoes.Columns["Quantidade"].HeaderText = "Qtd";
                    dgvMovimentacoes.Columns["Quantidade"].FillWeight = 45;
                }
                if (dgvMovimentacoes.Columns["Motivo"] != null)
                {
                    dgvMovimentacoes.Columns["Motivo"].HeaderText = "Motivo";
                    dgvMovimentacoes.Columns["Motivo"].FillWeight = 130;
                }
                if (dgvMovimentacoes.Columns["NomeUsuario"] != null)
                {
                    dgvMovimentacoes.Columns["NomeUsuario"].HeaderText = "Usuário";
                    dgvMovimentacoes.Columns["NomeUsuario"].FillWeight = 80;
                }
                if (dgvMovimentacoes.Columns["IdProduto"] != null) dgvMovimentacoes.Columns["IdProduto"].Visible = false;
                if (dgvMovimentacoes.Columns["IdUsuario"] != null) dgvMovimentacoes.Columns["IdUsuario"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar movimentações:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cboProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboTipo.SelectedItem == null)
            {
                MessageBox.Show("Selecione o tipo de movimentação.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MovimentacaoEstoque mov = new MovimentacaoEstoque
                {
                    IdProduto = Convert.ToInt32(cboProduto.SelectedValue),
                    IdUsuario = _idUsuarioLogado,
                    Tipo = cboTipo.SelectedItem.ToString(),
                    Quantidade = Convert.ToInt32(numQuantidade.Value),
                    Motivo = txtMotivo.Text.Trim()
                };

                _estoqueDAO.RegistrarMovimentacao(mov);
                MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMotivo.Clear();
                numQuantidade.Value = 1;
                CarregarEstoque();
                CarregarMovimentacoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro na movimentação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEstoque_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEstoque.Rows[e.RowIndex].DataBoundItem is Produto selecionado)
            {
                cboProduto.SelectedValue = selecionado.IdProduto;
                CarregarMovimentacoes(selecionado.IdProduto);
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            CarregarEstoque();
        }

        private void chkEstoqueBaixo_CheckedChanged(object sender, EventArgs e)
        {
            CarregarEstoque();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarEstoque();
            CarregarMovimentacoes();
        }
    }
}