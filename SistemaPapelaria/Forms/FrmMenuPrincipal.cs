using System;
using System.Windows.Forms;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public partial class FrmMenuPrincipal : Form
    {
        private readonly Usuario _usuarioLogado;

        public FrmMenuPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuarioLogado = usuario;
            CarregarDadosUsuario();
            AplicarPermissoes();
        }

        private void CarregarDadosUsuario()
        {
            if (_usuarioLogado != null)
            {
                lblUsuarioLogado.Text = "Usuário logado: " + _usuarioLogado.Nome + " (" + _usuarioLogado.Login + ")  |  Perfil: " + _usuarioLogado.Perfil;
                lblBoasVindas.Text = "Olá, " + _usuarioLogado.Nome + "!";
            }
        }

        private void MostrarAvisoEmConstrucao(string modulo)
        {
            MessageBox.Show("Módulo de " + modulo + " será implementado na próxima etapa.", "Em desenvolvimento", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmClientes telaClientes = new FrmClientes();
            telaClientes.ShowDialog();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            FrmCategorias telaCategorias = new FrmCategorias();
            telaCategorias.ShowDialog();
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos telaProdutos = new FrmProdutos();
            telaProdutos.ShowDialog();
        }

        private void btnFornecedores_Click(object sender, EventArgs e)
        {
            FrmFornecedores telaFornecedores = new FrmFornecedores();
            telaFornecedores.ShowDialog();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            int idLogado = _usuarioLogado != null ? _usuarioLogado.IdUsuario : 0;
            FrmUsuarios telaUsuarios = new FrmUsuarios(idLogado);
            telaUsuarios.ShowDialog();
        }

        private void btnEstoque_Click(object sender, EventArgs e)
        {
            int idLogado = _usuarioLogado != null ? _usuarioLogado.IdUsuario : 0;
            FrmEstoque telaEstoque = new FrmEstoque(idLogado);
            telaEstoque.ShowDialog();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            int idLogado = _usuarioLogado != null ? _usuarioLogado.IdUsuario : 0;
            FrmVenda telaVenda = new FrmVenda(idLogado);
            telaVenda.ShowDialog();
        }

        private void btnHistoricoRelatorios_Click(object sender, EventArgs e)
        {
            FrmHistoricoVendas telaHistorico = new FrmHistoricoVendas();
            telaHistorico.ShowDialog();
        }

        private void btnTrocarUsuario_Click(object sender, EventArgs e)
        {
            FrmLogin loginForm = new FrmLogin();
            loginForm.Show();
            this.Close();
        }

        private void AplicarPermissoes()
        {
            string perfil = _usuarioLogado != null && !string.IsNullOrWhiteSpace(_usuarioLogado.Perfil)
                ? _usuarioLogado.Perfil.Trim().ToUpper()
                : "OPERADOR";

            bool ehAdmin = (perfil == "ADMIN");

            // só ADMIN gerencia usuários do sistema
            if (btnUsuarios != null)
            {
                btnUsuarios.Enabled = ehAdmin;
                if (!ehAdmin)
                {
                    btnUsuarios.Text = "Usuários (Admin)";
                }
            }
        }
    }
}