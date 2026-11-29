using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmFornecedores : Form
    {
        private readonly FornecedorDAO _fornecedorDAO;

        public FrmFornecedores()
        {
            InitializeComponent();
            _fornecedorDAO = new FornecedorDAO();
        }

        private void FrmFornecedores_Load(object sender, EventArgs e)
        {
            CarregarFornecedores();
        }

        private void CarregarFornecedores(string filtro = "")
        {
            try
            {
                List<Fornecedor> lista = _fornecedorDAO.Listar(filtro);
                dgvFornecedores.DataSource = null;
                dgvFornecedores.DataSource = lista;

                if (dgvFornecedores.Columns["IdFornecedor"] != null)
                {
                    dgvFornecedores.Columns["IdFornecedor"].HeaderText = "Código";
                    dgvFornecedores.Columns["IdFornecedor"].FillWeight = 45;
                }
                if (dgvFornecedores.Columns["RazaoSocial"] != null)
                {
                    dgvFornecedores.Columns["RazaoSocial"].HeaderText = "Razão Social";
                    dgvFornecedores.Columns["RazaoSocial"].FillWeight = 145;
                }
                if (dgvFornecedores.Columns["Cnpj"] != null)
                {
                    dgvFornecedores.Columns["Cnpj"].HeaderText = "CNPJ";
                    dgvFornecedores.Columns["Cnpj"].FillWeight = 95;
                }
                if (dgvFornecedores.Columns["Telefone"] != null)
                {
                    dgvFornecedores.Columns["Telefone"].HeaderText = "Telefone";
                    dgvFornecedores.Columns["Telefone"].FillWeight = 85;
                }
                if (dgvFornecedores.Columns["Email"] != null)
                {
                    dgvFornecedores.Columns["Email"].HeaderText = "E-mail";
                    dgvFornecedores.Columns["Email"].FillWeight = 120;
                }
                if (dgvFornecedores.Columns["Ativo"] != null)
                {
                    dgvFornecedores.Columns["Ativo"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fornecedores:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtRazaoSocial.Clear();
            txtCnpj.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtRazaoSocial.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text))
            {
                MessageBox.Show("A razão social / nome do fornecedor é obrigatória.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRazaoSocial.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show("O CNPJ do fornecedor é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCnpj.Focus();
                return;
            }

            try
            {
                Fornecedor fornecedor = new Fornecedor
                {
                    RazaoSocial = txtRazaoSocial.Text.Trim(),
                    Cnpj = txtCnpj.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    _fornecedorDAO.Inserir(fornecedor);
                    MessageBox.Show("Fornecedor cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    fornecedor.IdFornecedor = Convert.ToInt32(txtId.Text);
                    _fornecedorDAO.Atualizar(fornecedor);
                    MessageBox.Show("Fornecedor atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarFornecedores(txtPesquisa.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar fornecedor:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um fornecedor na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir o fornecedor selecionado?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    _fornecedorDAO.Excluir(id);
                    MessageBox.Show("Fornecedor excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarFornecedores(txtPesquisa.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir fornecedor:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvFornecedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvFornecedores.Rows[e.RowIndex].DataBoundItem is Fornecedor selecionado)
            {
                txtId.Text = selecionado.IdFornecedor.ToString();
                txtRazaoSocial.Text = selecionado.RazaoSocial;
                txtCnpj.Text = selecionado.Cnpj;
                txtTelefone.Text = selecionado.Telefone;
                txtEmail.Text = selecionado.Email;
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarFornecedores(txtPesquisa.Text);
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarFornecedores(txtPesquisa.Text);
        }
    }
}