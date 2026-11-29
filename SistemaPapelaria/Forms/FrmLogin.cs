using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioDAO _usuarioDAO;

        public FrmLogin()
        {
            InitializeComponent();
            _usuarioDAO = new UsuarioDAO();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show(
                    "Informe o usuário e a senha.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario usuarioAutenticado = _usuarioDAO.Autenticar(login, senha);

                if (usuarioAutenticado == null)
                {
                    MessageBox.Show(
                        "Usuário ou senha inválidos (ou usuário inativo).",
                        "Acesso negado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtSenha.Clear();
                    txtSenha.Focus();
                    return;
                }

                this.Hide();
                FrmMenuPrincipal menu = new FrmMenuPrincipal(usuarioAutenticado);
                menu.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao conectar/autenticar no banco:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}