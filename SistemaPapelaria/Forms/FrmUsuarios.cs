using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioDAO _usuarioDAO;
        private readonly int _idUsuarioLogado;

        public FrmUsuarios(int idUsuarioLogado = 0)
        {
            InitializeComponent();
            _usuarioDAO = new UsuarioDAO();
            _idUsuarioLogado = idUsuarioLogado;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            if (cboPerfil.Items.Count > 0)
            {
                cboPerfil.SelectedIndex = 1; // OPERADOR por padrão
            }
            CarregarUsuarios();
        }

        private void CarregarUsuarios(string filtro = "")
        {
            try
            {
                List<Usuario> lista = _usuarioDAO.Listar(filtro);
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = lista;

                if (dgvUsuarios.Columns["IdUsuario"] != null)
                {
                    dgvUsuarios.Columns["IdUsuario"].HeaderText = "Código";
                    dgvUsuarios.Columns["IdUsuario"].FillWeight = 50;
                }
                if (dgvUsuarios.Columns["Nome"] != null)
                {
                    dgvUsuarios.Columns["Nome"].HeaderText = "Nome";
                    dgvUsuarios.Columns["Nome"].FillWeight = 150;
                }
                if (dgvUsuarios.Columns["Login"] != null)
                {
                    dgvUsuarios.Columns["Login"].HeaderText = "Login";
                    dgvUsuarios.Columns["Login"].FillWeight = 95;
                }
                if (dgvUsuarios.Columns["Perfil"] != null)
                {
                    dgvUsuarios.Columns["Perfil"].HeaderText = "Perfil";
                    dgvUsuarios.Columns["Perfil"].FillWeight = 75;
                }
                if (dgvUsuarios.Columns["CriadoEm"] != null)
                {
                    dgvUsuarios.Columns["CriadoEm"].HeaderText = "Criado em";
                    dgvUsuarios.Columns["CriadoEm"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvUsuarios.Columns["CriadoEm"].FillWeight = 100;
                }
                if (dgvUsuarios.Columns["Senha"] != null)
                {
                    dgvUsuarios.Columns["Senha"].Visible = false;
                }
                if (dgvUsuarios.Columns["Ativo"] != null)
                {
                    dgvUsuarios.Columns["Ativo"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar usuários:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            if (cboPerfil.Items.Count > 1)
            {
                cboPerfil.SelectedIndex = 1;
            }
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
                MessageBox.Show("O nome do usuário é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("O login do usuário é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("A senha do usuário é obrigatória.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Focus();
                return;
            }

            if (cboPerfil.SelectedItem == null)
            {
                MessageBox.Show("Selecione o perfil do usuário.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPerfil.Focus();
                return;
            }

            try
            {
                Usuario usuario = new Usuario
                {
                    Nome = txtNome.Text.Trim(),
                    Login = txtLogin.Text.Trim(),
                    Senha = txtSenha.Text,
                    Perfil = cboPerfil.SelectedItem.ToString()
                };

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    _usuarioDAO.Inserir(usuario);
                    MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    usuario.IdUsuario = Convert.ToInt32(txtId.Text);
                    _usuarioDAO.Atualizar(usuario);
                    MessageBox.Show("Usuário atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarUsuarios(txtPesquisa.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar usuário:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um usuário na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(txtId.Text);
            if (_idUsuarioLogado > 0 && id == _idUsuarioLogado)
            {
                MessageBox.Show("Você não pode excluir o usuário atualmente logado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir o usuário selecionado?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    _usuarioDAO.Excluir(id);
                    MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarUsuarios(txtPesquisa.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir usuário:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario selecionado)
            {
                txtId.Text = selecionado.IdUsuario.ToString();
                txtNome.Text = selecionado.Nome;
                txtLogin.Text = selecionado.Login;
                txtSenha.Text = selecionado.Senha;
                cboPerfil.SelectedItem = selecionado.Perfil;
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarUsuarios(txtPesquisa.Text);
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarUsuarios(txtPesquisa.Text);
        }
    }
}