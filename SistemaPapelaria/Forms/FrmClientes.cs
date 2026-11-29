using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteDAO _clienteDAO;

        public FrmClientes()
        {
            InitializeComponent();
            _clienteDAO = new ClienteDAO();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void CarregarClientes(string filtro = "")
        {
            try
            {
                List<Cliente> lista = _clienteDAO.Listar(filtro);
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = lista;

                if (dgvClientes.Columns["IdCliente"] != null)
                {
                    dgvClientes.Columns["IdCliente"].HeaderText = "Código";
                    dgvClientes.Columns["IdCliente"].FillWeight = 45;
                }
                if (dgvClientes.Columns["Nome"] != null)
                {
                    dgvClientes.Columns["Nome"].HeaderText = "Nome";
                    dgvClientes.Columns["Nome"].FillWeight = 130;
                }
                if (dgvClientes.Columns["CpfCnpj"] != null)
                {
                    dgvClientes.Columns["CpfCnpj"].HeaderText = "CPF / CNPJ";
                    dgvClientes.Columns["CpfCnpj"].FillWeight = 85;
                }
                if (dgvClientes.Columns["Telefone"] != null)
                {
                    dgvClientes.Columns["Telefone"].HeaderText = "Telefone";
                    dgvClientes.Columns["Telefone"].FillWeight = 80;
                }
                if (dgvClientes.Columns["Email"] != null)
                {
                    dgvClientes.Columns["Email"].HeaderText = "E-mail";
                    dgvClientes.Columns["Email"].FillWeight = 110;
                }
                if (dgvClientes.Columns["Endereco"] != null)
                {
                    dgvClientes.Columns["Endereco"].HeaderText = "Endereço";
                    dgvClientes.Columns["Endereco"].FillWeight = 120;
                }
                if (dgvClientes.Columns["Ativo"] != null)
                {
                    dgvClientes.Columns["Ativo"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtCpfCnpj.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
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
                MessageBox.Show("O nome do cliente é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            try
            {
                Cliente cliente = new Cliente
                {
                    Nome = txtNome.Text.Trim(),
                    CpfCnpj = txtCpfCnpj.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim()
                };

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    _clienteDAO.Inserir(cliente);
                    MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cliente.IdCliente = Convert.ToInt32(txtId.Text);
                    _clienteDAO.Atualizar(cliente);
                    MessageBox.Show("Cliente atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarClientes(txtPesquisa.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar cliente:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um cliente na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir o cliente selecionado?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    _clienteDAO.Excluir(id);
                    MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarClientes(txtPesquisa.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir cliente:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvClientes.Rows[e.RowIndex].DataBoundItem is Cliente selecionado)
            {
                txtId.Text = selecionado.IdCliente.ToString();
                txtNome.Text = selecionado.Nome;
                txtCpfCnpj.Text = selecionado.CpfCnpj;
                txtTelefone.Text = selecionado.Telefone;
                txtEmail.Text = selecionado.Email;
                txtEndereco.Text = selecionado.Endereco;
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarClientes(txtPesquisa.Text);
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarClientes(txtPesquisa.Text);
        }
    }
}