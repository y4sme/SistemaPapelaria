using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmCategorias : Form
    {
        private readonly CategoriaDAO _categoriaDAO;

        public FrmCategorias()
        {
            InitializeComponent();
            _categoriaDAO = new CategoriaDAO();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
        }

        private void CarregarCategorias(string filtro = "")
        {
            try
            {
                List<Categoria> lista = _categoriaDAO.Listar(filtro);
                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = lista;

                if (dgvCategorias.Columns["IdCategoria"] != null)
                {
                    dgvCategorias.Columns["IdCategoria"].HeaderText = "Código";
                    dgvCategorias.Columns["IdCategoria"].FillWeight = 55;
                }
                if (dgvCategorias.Columns["Nome"] != null)
                {
                    dgvCategorias.Columns["Nome"].HeaderText = "Categoria";
                    dgvCategorias.Columns["Nome"].FillWeight = 130;
                }
                if (dgvCategorias.Columns["Descricao"] != null)
                {
                    dgvCategorias.Columns["Descricao"].HeaderText = "Descrição";
                    dgvCategorias.Columns["Descricao"].FillWeight = 220;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            txtNome.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome da categoria é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            try
            {
                Categoria categoria = new Categoria
                {
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim()
                };

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    _categoriaDAO.Inserir(categoria);
                    MessageBox.Show("Categoria cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    categoria.IdCategoria = Convert.ToInt32(txtId.Text);
                    _categoriaDAO.Atualizar(categoria);
                    MessageBox.Show("Categoria atualizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarCategorias(txtPesquisa.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar categoria:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione uma categoria na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir a categoria selecionada?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    _categoriaDAO.Excluir(id);
                    MessageBox.Show("Categoria excluída com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarCategorias(txtPesquisa.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir categoria:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategorias.Rows[e.RowIndex].DataBoundItem is Categoria selecionada)
            {
                txtId.Text = selecionada.IdCategoria.ToString();
                txtNome.Text = selecionada.Nome;
                txtDescricao.Text = selecionada.Descricao;
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarCategorias(txtPesquisa.Text);
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarCategorias(txtPesquisa.Text);
        }
    }
}