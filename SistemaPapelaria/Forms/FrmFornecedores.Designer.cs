using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmFornecedores
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpDados;
        private Label lblId;
        private TextBox txtId;
        private Label lblRazaoSocial;
        private TextBox txtRazaoSocial;
        private Label lblCnpj;
        private TextBox txtCnpj;
        private Label lblTelefone;
        private TextBox txtTelefone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Label lblPesquisa;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvFornecedores;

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
            this.lblRazaoSocial = new Label();
            this.txtRazaoSocial = new TextBox();
            this.lblCnpj = new Label();
            this.txtCnpj = new TextBox();
            this.lblTelefone = new Label();
            this.txtTelefone = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.lblPesquisa = new Label();
            this.txtPesquisa = new TextBox();
            this.btnPesquisar = new Button();
            this.dgvFornecedores = new DataGridView();

            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFornecedores)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(420, 30);
            this.lblTitulo.Text = "Gerenciamento de Fornecedores";

            // grpDados
            this.grpDados.Controls.Add(this.btnExcluir);
            this.grpDados.Controls.Add(this.btnSalvar);
            this.grpDados.Controls.Add(this.btnNovo);
            this.grpDados.Controls.Add(this.txtEmail);
            this.grpDados.Controls.Add(this.lblEmail);
            this.grpDados.Controls.Add(this.txtTelefone);
            this.grpDados.Controls.Add(this.lblTelefone);
            this.grpDados.Controls.Add(this.txtCnpj);
            this.grpDados.Controls.Add(this.lblCnpj);
            this.grpDados.Controls.Add(this.txtRazaoSocial);
            this.grpDados.Controls.Add(this.lblRazaoSocial);
            this.grpDados.Controls.Add(this.txtId);
            this.grpDados.Controls.Add(this.lblId);
            this.grpDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpDados.Location = new Point(20, 52);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new Size(840, 190);
            this.grpDados.TabIndex = 0;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados do Fornecedor";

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

            // lblRazaoSocial & txtRazaoSocial
            this.lblRazaoSocial.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblRazaoSocial.Location = new Point(100, 28);
            this.lblRazaoSocial.Size = new Size(160, 18);
            this.lblRazaoSocial.Text = "Razão Social / Nome *";

            this.txtRazaoSocial.Font = new Font("Segoe UI", 9.5F);
            this.txtRazaoSocial.Location = new Point(100, 48);
            this.txtRazaoSocial.Name = "txtRazaoSocial";
            this.txtRazaoSocial.Size = new Size(340, 24);

            // lblCnpj & txtCnpj
            this.lblCnpj.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCnpj.Location = new Point(455, 28);
            this.lblCnpj.Size = new Size(100, 18);
            this.lblCnpj.Text = "CNPJ *";

            this.txtCnpj.Font = new Font("Segoe UI", 9.5F);
            this.txtCnpj.Location = new Point(455, 48);
            this.txtCnpj.Name = "txtCnpj";
            this.txtCnpj.Size = new Size(180, 24);

            // lblTelefone & txtTelefone
            this.lblTelefone.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTelefone.Location = new Point(650, 28);
            this.lblTelefone.Size = new Size(100, 18);
            this.lblTelefone.Text = "Telefone";

            this.txtTelefone.Font = new Font("Segoe UI", 9.5F);
            this.txtTelefone.Location = new Point(650, 48);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new Size(170, 24);

            // lblEmail & txtEmail
            this.lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEmail.Location = new Point(16, 82);
            this.lblEmail.Size = new Size(120, 18);
            this.lblEmail.Text = "E-mail";

            this.txtEmail.Font = new Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new Point(16, 102);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(360, 24);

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
            this.lblPesquisa.Text = "Buscar (Nome ou CNPJ):";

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

            // dgvFornecedores
            this.dgvFornecedores.AllowUserToAddRows = false;
            this.dgvFornecedores.AllowUserToDeleteRows = false;
            this.dgvFornecedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFornecedores.BackgroundColor = Color.White;
            this.dgvFornecedores.Location = new Point(20, 294);
            this.dgvFornecedores.MultiSelect = false;
            this.dgvFornecedores.Name = "dgvFornecedores";
            this.dgvFornecedores.ReadOnly = true;
            this.dgvFornecedores.RowHeadersVisible = false;
            this.dgvFornecedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFornecedores.Size = new Size(840, 235);
            this.dgvFornecedores.CellClick += new DataGridViewCellEventHandler(this.dgvFornecedores_CellClick);

            // FrmFornecedores
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(880, 548);
            this.Controls.Add(this.dgvFornecedores);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmFornecedores";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Fornecedores - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmFornecedores_Load);

            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFornecedores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}