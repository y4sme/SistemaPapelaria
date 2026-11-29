using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMenu;
        private Panel pnlTopo;
        private Panel pnlConteudo;
        private Label lblTituloMenu;
        private Label lblUsuarioLogado;
        private Label lblBoasVindas;
        private Label lblResumo;
        private Button btnClientes;
        private Button btnCategorias;
        private Button btnProdutos;
        private Button btnFornecedores;
        private Button btnUsuarios;
        private Button btnEstoque;
        private Button btnVendas;
        private Button btnHistoricoRelatorios;
        private Button btnTrocarUsuario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMenu = new Panel();
            this.pnlTopo = new Panel();
            this.pnlConteudo = new Panel();
            this.lblTituloMenu = new Label();
            this.lblUsuarioLogado = new Label();
            this.lblBoasVindas = new Label();
            this.lblResumo = new Label();
            this.btnClientes = new Button();
            this.btnCategorias = new Button();
            this.btnProdutos = new Button();
            this.btnFornecedores = new Button();
            this.btnUsuarios = new Button();
            this.btnEstoque = new Button();
            this.btnVendas = new Button();
            this.btnHistoricoRelatorios = new Button();
            this.btnTrocarUsuario = new Button();

            this.pnlMenu.SuspendLayout();
            this.pnlTopo.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            this.SuspendLayout();

            // pnlMenu
            this.pnlMenu.BackColor = Color.FromArgb(24, 58, 92);
            this.pnlMenu.Controls.Add(this.btnTrocarUsuario);
            this.pnlMenu.Controls.Add(this.btnHistoricoRelatorios);
            this.pnlMenu.Controls.Add(this.btnVendas);
            this.pnlMenu.Controls.Add(this.btnEstoque);
            this.pnlMenu.Controls.Add(this.btnUsuarios);
            this.pnlMenu.Controls.Add(this.btnFornecedores);
            this.pnlMenu.Controls.Add(this.btnProdutos);
            this.pnlMenu.Controls.Add(this.btnCategorias);
            this.pnlMenu.Controls.Add(this.btnClientes);
            this.pnlMenu.Controls.Add(this.lblTituloMenu);
            this.pnlMenu.Dock = DockStyle.Left;
            this.pnlMenu.Location = new Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new Size(220, 560);
            this.pnlMenu.TabIndex = 0;

            // lblTituloMenu
            this.lblTituloMenu.ForeColor = Color.White;
            this.lblTituloMenu.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTituloMenu.Location = new Point(16, 20);
            this.lblTituloMenu.Name = "lblTituloMenu";
            this.lblTituloMenu.Size = new Size(190, 30);
            this.lblTituloMenu.Text = "Papelaria Menu";

            // pnlTopo
            this.pnlTopo.BackColor = Color.White;
            this.pnlTopo.Controls.Add(this.lblUsuarioLogado);
            this.pnlTopo.Dock = DockStyle.Top;
            this.pnlTopo.Location = new Point(220, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new Size(680, 55);
            this.pnlTopo.TabIndex = 1;

            // lblUsuarioLogado
            this.lblUsuarioLogado.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblUsuarioLogado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblUsuarioLogado.Location = new Point(20, 18);
            this.lblUsuarioLogado.Name = "lblUsuarioLogado";
            this.lblUsuarioLogado.Size = new Size(640, 22);
            this.lblUsuarioLogado.Text = "Usuário: -";

            // pnlConteudo
            this.pnlConteudo.BackColor = Color.FromArgb(244, 246, 249);
            this.pnlConteudo.Controls.Add(this.lblResumo);
            this.pnlConteudo.Controls.Add(this.lblBoasVindas);
            this.pnlConteudo.Dock = DockStyle.Fill;
            this.pnlConteudo.Location = new Point(220, 55);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Size = new Size(680, 505);
            this.pnlConteudo.TabIndex = 2;

            // lblBoasVindas
            this.lblBoasVindas.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblBoasVindas.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBoasVindas.Location = new Point(28, 28);
            this.lblBoasVindas.Name = "lblBoasVindas";
            this.lblBoasVindas.Size = new Size(600, 38);
            this.lblBoasVindas.Text = "Painel da Papelaria";

            // lblResumo
            this.lblResumo.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblResumo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblResumo.Location = new Point(28, 75);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Size = new Size(610, 120);
            this.lblResumo.Text = "Selecione uma opção no menu lateral para gerenciar clientes, categorias, produtos, fornecedores, usuários, estoque ou vendas.";

            int topBotao = 65;
            int passo = 46;

            ConfigurarBotaoMenu(this.btnClientes, "Clientes", topBotao, new EventHandler(this.btnClientes_Click));
            ConfigurarBotaoMenu(this.btnCategorias, "Categorias", topBotao + passo, new EventHandler(this.btnCategorias_Click));
            ConfigurarBotaoMenu(this.btnProdutos, "Produtos", topBotao + passo * 2, new EventHandler(this.btnProdutos_Click));
            ConfigurarBotaoMenu(this.btnFornecedores, "Fornecedores", topBotao + passo * 3, new EventHandler(this.btnFornecedores_Click));
            ConfigurarBotaoMenu(this.btnUsuarios, "Usuários", topBotao + passo * 4, new EventHandler(this.btnUsuarios_Click));
            ConfigurarBotaoMenu(this.btnEstoque, "Estoque", topBotao + passo * 5, new EventHandler(this.btnEstoque_Click));
            ConfigurarBotaoMenu(this.btnVendas, "Registrar Venda", topBotao + passo * 6, new EventHandler(this.btnVendas_Click));
            ConfigurarBotaoMenu(this.btnHistoricoRelatorios, "Histórico e Relatórios", topBotao + passo * 7, new EventHandler(this.btnHistoricoRelatorios_Click));

            // btnTrocarUsuario
            this.btnTrocarUsuario.BackColor = Color.FromArgb(15, 38, 61);
            this.btnTrocarUsuario.FlatStyle = FlatStyle.Flat;
            this.btnTrocarUsuario.FlatAppearance.BorderSize = 0;
            this.btnTrocarUsuario.ForeColor = Color.White;
            this.btnTrocarUsuario.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTrocarUsuario.Location = new Point(16, 502);
            this.btnTrocarUsuario.Name = "btnTrocarUsuario";
            this.btnTrocarUsuario.Size = new Size(188, 36);
            this.btnTrocarUsuario.Text = "Trocar Usuário / Sair";
            this.btnTrocarUsuario.UseVisualStyleBackColor = false;
            this.btnTrocarUsuario.Click += new EventHandler(this.btnTrocarUsuario_Click);

            // FrmMenuPrincipal
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 560);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new Size(820, 520);
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menu Principal - Sistema Papelaria";

            this.pnlMenu.ResumeLayout(false);
            this.pnlTopo.ResumeLayout(false);
            this.pnlConteudo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigurarBotaoMenu(Button btn, string texto, int top, EventHandler clique)
        {
            btn.BackColor = Color.FromArgb(35, 78, 122);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.Location = new Point(16, top);
            btn.Name = "btn" + texto.Replace(" ", "").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ã", "a").Replace("õ", "o").Replace("ç", "c");
            btn.Size = new Size(188, 38);
            btn.Text = texto;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.UseVisualStyleBackColor = false;
            btn.Click += clique;
        }
    }
}