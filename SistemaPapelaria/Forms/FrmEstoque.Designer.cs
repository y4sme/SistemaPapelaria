using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmEstoque
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpMovimento;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblQuantidade;
        private NumericUpDown numQuantidade;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Button btnRegistrar;
        private Label lblFiltro;
        private TextBox txtFiltro;
        private CheckBox chkEstoqueBaixo;
        private Button btnAtualizar;
        private Label lblGradeEstoque;
        private DataGridView dgvEstoque;
        private Label lblGradeMov;
        private DataGridView dgvMovimentacoes;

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
            this.grpMovimento = new GroupBox();
            this.lblProduto = new Label();
            this.cboProduto = new ComboBox();
            this.lblTipo = new Label();
            this.cboTipo = new ComboBox();
            this.lblQuantidade = new Label();
            this.numQuantidade = new NumericUpDown();
            this.lblMotivo = new Label();
            this.txtMotivo = new TextBox();
            this.btnRegistrar = new Button();
            this.lblFiltro = new Label();
            this.txtFiltro = new TextBox();
            this.chkEstoqueBaixo = new CheckBox();
            this.btnAtualizar = new Button();
            this.lblGradeEstoque = new Label();
            this.dgvEstoque = new DataGridView();
            this.lblGradeMov = new Label();
            this.dgvMovimentacoes = new DataGridView();

            this.grpMovimento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstoque)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimentacoes)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(460, 28);
            this.lblTitulo.Text = "Controle de Estoque e Movimentações";

            // grpMovimento
            this.grpMovimento.Controls.Add(this.btnRegistrar);
            this.grpMovimento.Controls.Add(this.txtMotivo);
            this.grpMovimento.Controls.Add(this.lblMotivo);
            this.grpMovimento.Controls.Add(this.numQuantidade);
            this.grpMovimento.Controls.Add(this.lblQuantidade);
            this.grpMovimento.Controls.Add(this.cboTipo);
            this.grpMovimento.Controls.Add(this.lblTipo);
            this.grpMovimento.Controls.Add(this.cboProduto);
            this.grpMovimento.Controls.Add(this.lblProduto);
            this.grpMovimento.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpMovimento.Location = new Point(20, 46);
            this.grpMovimento.Name = "grpMovimento";
            this.grpMovimento.Size = new Size(940, 125);
            this.grpMovimento.TabIndex = 0;
            this.grpMovimento.TabStop = false;
            this.grpMovimento.Text = "Nova Movimentação";

            // lblProduto & cboProduto
            this.lblProduto.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblProduto.Location = new Point(16, 26);
            this.lblProduto.Size = new Size(100, 18);
            this.lblProduto.Text = "Produto *";

            this.cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProduto.Font = new Font("Segoe UI", 9.5F);
            this.cboProduto.Location = new Point(16, 46);
            this.cboProduto.Name = "cboProduto";
            this.cboProduto.Size = new Size(310, 25);

            // lblTipo & cboTipo
            this.lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTipo.Location = new Point(340, 26);
            this.lblTipo.Size = new Size(80, 18);
            this.lblTipo.Text = "Tipo *";

            this.cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTipo.Font = new Font("Segoe UI", 9.5F);
            this.cboTipo.Items.AddRange(new object[] { "ENTRADA", "SAIDA", "AJUSTE" });
            this.cboTipo.Location = new Point(340, 46);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new Size(125, 25);

            // lblQuantidade & numQuantidade
            this.lblQuantidade.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblQuantidade.Location = new Point(478, 26);
            this.lblQuantidade.Size = new Size(105, 18);
            this.lblQuantidade.Text = "Qtd / Novo Saldo *";

            this.numQuantidade.Font = new Font("Segoe UI", 9.5F);
            this.numQuantidade.Location = new Point(478, 46);
            this.numQuantidade.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantidade.Name = "numQuantidade";
            this.numQuantidade.Size = new Size(115, 24);
            this.numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblMotivo & txtMotivo
            this.lblMotivo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblMotivo.Location = new Point(606, 26);
            this.lblMotivo.Size = new Size(180, 18);
            this.lblMotivo.Text = "Motivo / Observação";

            this.txtMotivo.Font = new Font("Segoe UI", 9.5F);
            this.txtMotivo.Location = new Point(606, 46);
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new Size(318, 24);

            // btnRegistrar
            this.btnRegistrar.BackColor = Color.FromArgb(24, 58, 92);
            this.btnRegistrar.FlatStyle = FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.ForeColor = Color.White;
            this.btnRegistrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRegistrar.Location = new Point(16, 80);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new Size(175, 34);
            this.btnRegistrar.Text = "Registrar Movimentação";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new EventHandler(this.btnRegistrar_Click);

            // Filtros da posição de estoque
            this.lblFiltro.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFiltro.Location = new Point(20, 184);
            this.lblFiltro.Size = new Size(65, 22);
            this.lblFiltro.Text = "Buscar:";

            this.txtFiltro.Font = new Font("Segoe UI", 9.5F);
            this.txtFiltro.Location = new Point(90, 181);
            this.txtFiltro.Name = "txtFiltro";
            this.txtFiltro.Size = new Size(250, 24);
            this.txtFiltro.TextChanged += new EventHandler(this.txtFiltro_TextChanged);

            this.chkEstoqueBaixo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.chkEstoqueBaixo.ForeColor = Color.FromArgb(185, 28, 28);
            this.chkEstoqueBaixo.Location = new Point(355, 181);
            this.chkEstoqueBaixo.Name = "chkEstoqueBaixo";
            this.chkEstoqueBaixo.Size = new Size(210, 24);
            this.chkEstoqueBaixo.Text = "Apenas estoque baixo";
            this.chkEstoqueBaixo.CheckedChanged += new EventHandler(this.chkEstoqueBaixo_CheckedChanged);

            this.btnAtualizar.BackColor = Color.FromArgb(35, 78, 122);
            this.btnAtualizar.FlatStyle = FlatStyle.Flat;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.ForeColor = Color.White;
            this.btnAtualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAtualizar.Location = new Point(575, 180);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new Size(100, 26);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new EventHandler(this.btnAtualizar_Click);

            // lblGradeEstoque & dgvEstoque
            this.lblGradeEstoque.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGradeEstoque.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblGradeEstoque.Location = new Point(20, 212);
            this.lblGradeEstoque.Name = "lblGradeEstoque";
            this.lblGradeEstoque.Size = new Size(400, 20);
            this.lblGradeEstoque.Text = "Posição Atual do Estoque";

            this.dgvEstoque.AllowUserToAddRows = false;
            this.dgvEstoque.AllowUserToDeleteRows = false;
            this.dgvEstoque.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEstoque.BackgroundColor = Color.White;
            this.dgvEstoque.Location = new Point(20, 234);
            this.dgvEstoque.MultiSelect = false;
            this.dgvEstoque.Name = "dgvEstoque";
            this.dgvEstoque.ReadOnly = true;
            this.dgvEstoque.RowHeadersVisible = false;
            this.dgvEstoque.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEstoque.Size = new Size(940, 165);
            this.dgvEstoque.CellClick += new DataGridViewCellEventHandler(this.dgvEstoque_CellClick);

            // lblGradeMov & dgvMovimentacoes
            this.lblGradeMov.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGradeMov.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblGradeMov.Location = new Point(20, 406);
            this.lblGradeMov.Name = "lblGradeMov";
            this.lblGradeMov.Size = new Size(400, 20);
            this.lblGradeMov.Text = "Últimas Movimentações";

            this.dgvMovimentacoes.AllowUserToAddRows = false;
            this.dgvMovimentacoes.AllowUserToDeleteRows = false;
            this.dgvMovimentacoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimentacoes.BackgroundColor = Color.White;
            this.dgvMovimentacoes.Location = new Point(20, 428);
            this.dgvMovimentacoes.MultiSelect = false;
            this.dgvMovimentacoes.Name = "dgvMovimentacoes";
            this.dgvMovimentacoes.ReadOnly = true;
            this.dgvMovimentacoes.RowHeadersVisible = false;
            this.dgvMovimentacoes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimentacoes.Size = new Size(940, 155);

            // FrmEstoque
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(980, 600);
            this.Controls.Add(this.dgvMovimentacoes);
            this.Controls.Add(this.lblGradeMov);
            this.Controls.Add(this.dgvEstoque);
            this.Controls.Add(this.lblGradeEstoque);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.chkEstoqueBaixo);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.grpMovimento);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmEstoque";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Estoque e Movimentações - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmEstoque_Load);

            this.grpMovimento.ResumeLayout(false);
            this.grpMovimento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstoque)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimentacoes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}