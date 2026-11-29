using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpDados;
        private Label lblId;
        private TextBox txtId;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblSenha;
        private TextBox txtSenha;
        private Label lblPerfil;
        private ComboBox cboPerfil;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Label lblPesquisa;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvUsuarios;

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
            this.lblTitulo = new Label();
            this.grpDados = new GroupBox();
            this.lblId = new Label();
            this.txtId = new TextBox();
            this.lblNome = new Label();
            this.txtNome = new TextBox();
            this.lblLogin = new Label();
            this.txtLogin = new TextBox();
            this.lblSenha = new Label();
            this.txtSenha = new TextBox();
            this.lblPerfil = new Label();
            this.cboPerfil = new ComboBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.lblPesquisa = new Label();
            this.txtPesquisa = new TextBox();
            this.btnPesquisar = new Button();
            this.dgvUsuarios = new DataGridView();

            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(420, 30);
            this.lblTitulo.Text = "Gerenciamento de Usuários";

            // grpDados
            this.grpDados.Controls.Add(this.btnExcluir);
            this.grpDados.Controls.Add(this.btnSalvar);
            this.grpDados.Controls.Add(this.btnNovo);
            this.grpDados.Controls.Add(this.cboPerfil);
            this.grpDados.Controls.Add(this.lblPerfil);
            this.grpDados.Controls.Add(this.txtSenha);
            this.grpDados.Controls.Add(this.lblSenha);
            this.grpDados.Controls.Add(this.txtLogin);
            this.grpDados.Controls.Add(this.lblLogin);
            this.grpDados.Controls.Add(this.txtNome);
            this.grpDados.Controls.Add(this.lblNome);
            this.grpDados.Controls.Add(this.txtId);
            this.grpDados.Controls.Add(this.lblId);
            this.grpDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpDados.Location = new Point(20, 52);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new Size(840, 190);
            this.grpDados.TabIndex = 0;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados do Usuário";

            // lblId & txtId
            this.lblId.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblId.Location = new Point(16, 28);
            this.lblId.Size = new Size(55, 18);
            this.lblId.Text = "Código";

            this.txtId.Font = new Font("Segoe UI", 9.5F);
            this.txtId.Location = new Point(16, 48);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.BackColor = Color.FromArgb(238, 242, 246);
            this.txtId.Size = new Size(70, 24);

            // lblNome & txtNome
            this.lblNome.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblNome.Location = new Point(100, 28);
            this.lblNome.Size = new Size(150, 18);
            this.lblNome.Text = "Nome Completo *";

            this.txtNome.Font = new Font("Segoe UI", 9.5F);
            this.txtNome.Location = new Point(100, 48);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new Size(340, 24);

            // lblLogin & txtLogin
            this.lblLogin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblLogin.Location = new Point(455, 28);
            this.lblLogin.Size = new Size(100, 18);
            this.lblLogin.Text = "Login *";

            this.txtLogin.Font = new Font("Segoe UI", 9.5F);
            this.txtLogin.Location = new Point(455, 48);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(180, 24);

            // lblPerfil & cboPerfil
            this.lblPerfil.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblPerfil.Location = new Point(650, 28);
            this.lblPerfil.Size = new Size(100, 18);
            this.lblPerfil.Text = "Perfil *";

            this.cboPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPerfil.Font = new Font("Segoe UI", 9.5F);
            this.cboPerfil.Items.AddRange(new object[] { "ADMIN", "OPERADOR" });
            this.cboPerfil.Location = new Point(650, 48);
            this.cboPerfil.Name = "cboPerfil";
            this.cboPerfil.Size = new Size(170, 25);

            // lblSenha & txtSenha
            this.lblSenha.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblSenha.Location = new Point(16, 82);
            this.lblSenha.Size = new Size(120, 18);
            this.lblSenha.Text = "Senha *";

            this.txtSenha.Font = new Font("Segoe UI", 9.5F);
            this.txtSenha.Location = new Point(16, 102);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Size = new Size(240, 24);
            this.txtSenha.UseSystemPasswordChar = true;

            // btnNovo
            this.btnNovo.BackColor = Color.FromArgb(100, 116, 139);
            this.btnNovo.FlatStyle = FlatStyle.Flat;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.ForeColor = Color.White;
            this.btnNovo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnNovo.Location = new Point(16, 140);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new Size(115, 34);
            this.btnNovo.Text = "Novo / Limpar";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new EventHandler(this.btnNovo_Click);

            // btnSalvar
            this.btnSalvar.BackColor = Color.FromArgb(24, 58, 92);
            this.btnSalvar.FlatStyle = FlatStyle.Flat;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.ForeColor = Color.White;
            this.btnSalvar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSalvar.Location = new Point(142, 140);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new Size(115, 34);
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new EventHandler(this.btnSalvar_Click);

            // btnExcluir
            this.btnExcluir.BackColor = Color.FromArgb(185, 28, 28);
            this.btnExcluir.FlatStyle = FlatStyle.Flat;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.ForeColor = Color.White;
            this.btnExcluir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnExcluir.Location = new Point(268, 140);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new Size(115, 34);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new EventHandler(this.btnExcluir_Click);

            // Pesquisa
            this.lblPesquisa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPesquisa.Location = new Point(20, 258);
            this.lblPesquisa.Size = new Size(170, 22);
            this.lblPesquisa.Text = "Buscar (Nome ou Login):";

            this.txtPesquisa.Font = new Font("Segoe UI", 9.5F);
            this.txtPesquisa.Location = new Point(195, 255);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new Size(320, 24);
            this.txtPesquisa.TextChanged += new EventHandler(this.txtPesquisa_TextChanged);

            this.btnPesquisar.BackColor = Color.FromArgb(35, 78, 122);
            this.btnPesquisar.FlatStyle = FlatStyle.Flat;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.ForeColor = Color.White;
            this.btnPesquisar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPesquisar.Location = new Point(525, 254);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new Size(100, 27);
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new EventHandler(this.btnPesquisar_Click);

            // dgvUsuarios
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.BackgroundColor = Color.White;
            this.dgvUsuarios.Location = new Point(20, 294);
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.Size = new Size(840, 235);
            this.dgvUsuarios.CellClick += new DataGridViewCellEventHandler(this.dgvUsuarios_CellClick);

            // FrmUsuarios
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(880, 548);
            this.Controls.Add(this.dgvUsuarios);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmUsuarios";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Usuários - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmUsuarios_Load);

            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}