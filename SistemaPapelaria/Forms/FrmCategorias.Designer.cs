using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmCategorias
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpDados;
        private Label lblId;
        private TextBox txtId;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Label lblPesquisa;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvCategorias;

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
            this.lblDescricao = new Label();
            this.txtDescricao = new TextBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.lblPesquisa = new Label();
            this.txtPesquisa = new TextBox();
            this.btnPesquisar = new Button();
            this.dgvCategorias = new DataGridView();

            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(400, 30);
            this.lblTitulo.Text = "Gerenciamento de Categorias";

            // grpDados
            this.grpDados.Controls.Add(this.btnExcluir);
            this.grpDados.Controls.Add(this.btnSalvar);
            this.grpDados.Controls.Add(this.btnNovo);
            this.grpDados.Controls.Add(this.txtDescricao);
            this.grpDados.Controls.Add(this.lblDescricao);
            this.grpDados.Controls.Add(this.txtNome);
            this.grpDados.Controls.Add(this.lblNome);
            this.grpDados.Controls.Add(this.txtId);
            this.grpDados.Controls.Add(this.lblId);
            this.grpDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpDados.Location = new Point(20, 52);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new Size(760, 175);
            this.grpDados.TabIndex = 0;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados da Categoria";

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
            this.lblNome.Text = "Nome da Categoria *";

            this.txtNome.Font = new Font("Segoe UI", 9.5F);
            this.txtNome.Location = new Point(105, 48);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new Size(250, 24);

            // lblDescricao & txtDescricao
            this.lblDescricao.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblDescricao.Location = new Point(370, 28);
            this.lblDescricao.Size = new Size(150, 18);
            this.lblDescricao.Text = "Descrição";

            this.txtDescricao.Font = new Font("Segoe UI", 9.5F);
            this.txtDescricao.Location = new Point(370, 48);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new Size(370, 24);

            // btnNovo
            this.btnNovo.BackColor = Color.FromArgb(100, 116, 139);
            this.btnNovo.FlatStyle = FlatStyle.Flat;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.ForeColor = Color.White;
            this.btnNovo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnNovo.Location = new Point(16, 118);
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
            this.btnSalvar.Location = new Point(142, 118);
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
            this.btnExcluir.Location = new Point(268, 118);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new Size(115, 34);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new EventHandler(this.btnExcluir_Click);

            // Pesquisa
            this.lblPesquisa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPesquisa.Location = new Point(20, 243);
            this.lblPesquisa.Size = new Size(90, 22);
            this.lblPesquisa.Text = "Buscar:";

            this.txtPesquisa.Font = new Font("Segoe UI", 9.5F);
            this.txtPesquisa.Location = new Point(115, 240);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new Size(320, 24);
            this.txtPesquisa.TextChanged += new EventHandler(this.txtPesquisa_TextChanged);

            this.btnPesquisar.BackColor = Color.FromArgb(35, 78, 122);
            this.btnPesquisar.FlatStyle = FlatStyle.Flat;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.ForeColor = Color.White;
            this.btnPesquisar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPesquisar.Location = new Point(445, 239);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new Size(100, 27);
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new EventHandler(this.btnPesquisar_Click);

            // dgvCategorias
            this.dgvCategorias.AllowUserToAddRows = false;
            this.dgvCategorias.AllowUserToDeleteRows = false;
            this.dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategorias.BackgroundColor = Color.White;
            this.dgvCategorias.Location = new Point(20, 278);
            this.dgvCategorias.MultiSelect = false;
            this.dgvCategorias.Name = "dgvCategorias";
            this.dgvCategorias.ReadOnly = true;
            this.dgvCategorias.RowHeadersVisible = false;
            this.dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategorias.Size = new Size(760, 220);
            this.dgvCategorias.CellClick += new DataGridViewCellEventHandler(this.dgvCategorias_CellClick);

            // FrmCategorias
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(800, 518);
            this.Controls.Add(this.dgvCategorias);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCategorias";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Categorias - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmCategorias_Load);

            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}