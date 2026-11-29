using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpDados;
        private Label lblId;
        private TextBox txtId;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblCpfCnpj;
        private TextBox txtCpfCnpj;
        private Label lblTelefone;
        private TextBox txtTelefone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblEndereco;
        private TextBox txtEndereco;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Label lblPesquisa;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvClientes;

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
            this.lblCpfCnpj = new Label();
            this.txtCpfCnpj = new TextBox();
            this.lblTelefone = new Label();
            this.txtTelefone = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblEndereco = new Label();
            this.txtEndereco = new TextBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.lblPesquisa = new Label();
            this.txtPesquisa = new TextBox();
            this.btnPesquisar = new Button();
            this.dgvClientes = new DataGridView();

            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(400, 30);
            this.lblTitulo.Text = "Gerenciamento de Clientes";

            // grpDados
            this.grpDados.Controls.Add(this.btnExcluir);
            this.grpDados.Controls.Add(this.btnSalvar);
            this.grpDados.Controls.Add(this.btnNovo);
            this.grpDados.Controls.Add(this.txtEndereco);
            this.grpDados.Controls.Add(this.lblEndereco);
            this.grpDados.Controls.Add(this.txtEmail);
            this.grpDados.Controls.Add(this.lblEmail);
            this.grpDados.Controls.Add(this.txtTelefone);
            this.grpDados.Controls.Add(this.lblTelefone);
            this.grpDados.Controls.Add(this.txtCpfCnpj);
            this.grpDados.Controls.Add(this.lblCpfCnpj);
            this.grpDados.Controls.Add(this.txtNome);
            this.grpDados.Controls.Add(this.lblNome);
            this.grpDados.Controls.Add(this.txtId);
            this.grpDados.Controls.Add(this.lblId);
            this.grpDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpDados.Location = new Point(20, 52);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new Size(820, 195);
            this.grpDados.TabIndex = 0;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados do Cliente";

            // lblId & txtId
            this.lblId.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblId.Location = new Point(16, 28);
            this.lblId.Size = new Size(60, 18);
            this.lblId.Text = "Código";

            this.txtId.Font = new Font("Segoe UI", 9.5F);
            this.txtId.Location = new Point(16, 48);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.BackColor = Color.FromArgb(238, 242, 246);
            this.txtId.Size = new Size(75, 24);

            // lblNome & txtNome
            this.lblNome.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblNome.Location = new Point(105, 28);
            this.lblNome.Size = new Size(150, 18);
            this.lblNome.Text = "Nome Completo *";

            this.txtNome.Font = new Font("Segoe UI", 9.5F);
            this.txtNome.Location = new Point(105, 48);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new Size(340, 24);

            // lblCpfCnpj & txtCpfCnpj
            this.lblCpfCnpj.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCpfCnpj.Location = new Point(460, 28);
            this.lblCpfCnpj.Size = new Size(120, 18);
            this.lblCpfCnpj.Text = "CPF / CNPJ";

            this.txtCpfCnpj.Font = new Font("Segoe UI", 9.5F);
            this.txtCpfCnpj.Location = new Point(460, 48);
            this.txtCpfCnpj.Name = "txtCpfCnpj";
            this.txtCpfCnpj.Size = new Size(165, 24);

            // lblTelefone & txtTelefone
            this.lblTelefone.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTelefone.Location = new Point(640, 28);
            this.lblTelefone.Size = new Size(120, 18);
            this.lblTelefone.Text = "Telefone";

            this.txtTelefone.Font = new Font("Segoe UI", 9.5F);
            this.txtTelefone.Location = new Point(640, 48);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new Size(160, 24);

            // lblEmail & txtEmail
            this.lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEmail.Location = new Point(16, 84);
            this.lblEmail.Size = new Size(120, 18);
            this.lblEmail.Text = "E-mail";

            this.txtEmail.Font = new Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new Point(16, 104);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(310, 24);

            // lblEndereco & txtEndereco
            this.lblEndereco.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEndereco.Location = new Point(342, 84);
            this.lblEndereco.Size = new Size(120, 18);
            this.lblEndereco.Text = "Endereço";

            this.txtEndereco.Font = new Font("Segoe UI", 9.5F);
            this.txtEndereco.Location = new Point(342, 104);
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.Size = new Size(458, 24);

            // btnNovo
            this.btnNovo.BackColor = Color.FromArgb(100, 116, 139);
            this.btnNovo.FlatStyle = FlatStyle.Flat;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.ForeColor = Color.White;
            this.btnNovo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnNovo.Location = new Point(16, 144);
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
            this.btnSalvar.Location = new Point(142, 144);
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
            this.btnExcluir.Location = new Point(268, 144);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new Size(115, 34);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new EventHandler(this.btnExcluir_Click);

            // Pesquisa
            this.lblPesquisa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPesquisa.Location = new Point(20, 263);
            this.lblPesquisa.Size = new Size(165, 22);
            this.lblPesquisa.Text = "Buscar (Nome ou CPF):";

            this.txtPesquisa.Font = new Font("Segoe UI", 9.5F);
            this.txtPesquisa.Location = new Point(190, 260);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new Size(320, 24);
            this.txtPesquisa.TextChanged += new EventHandler(this.txtPesquisa_TextChanged);

            this.btnPesquisar.BackColor = Color.FromArgb(35, 78, 122);
            this.btnPesquisar.FlatStyle = FlatStyle.Flat;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.ForeColor = Color.White;
            this.btnPesquisar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPesquisar.Location = new Point(520, 259);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new Size(100, 27);
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new EventHandler(this.btnPesquisar_Click);

            // dgvClientes
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.BackgroundColor = Color.White;
            this.dgvClientes.Location = new Point(20, 298);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new Size(820, 230);
            this.dgvClientes.CellClick += new DataGridViewCellEventHandler(this.dgvClientes_CellClick);

            // FrmClientes
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(860, 548);
            this.Controls.Add(this.dgvClientes);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmClientes";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Clientes - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmClientes_Load);

            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}