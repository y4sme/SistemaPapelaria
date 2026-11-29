using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmProdutos
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpDados;
        private Label lblId;
        private TextBox txtId;
        private Label lblCodigoBarras;
        private TextBox txtCodigoBarras;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Label lblPrecoVenda;
        private TextBox txtPrecoVenda;
        private Label lblEstoqueMinimo;
        private NumericUpDown numEstoqueMinimo;
        private Label lblEstoqueInicial;
        private NumericUpDown numEstoqueInicial;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Label lblPesquisa;
        private TextBox txtPesquisa;
        private Label lblFiltroCategoria;
        private ComboBox cboFiltroCategoria;
        private Button btnPesquisar;
        private DataGridView dgvProdutos;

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
            this.lblCodigoBarras = new Label();
            this.txtCodigoBarras = new TextBox();
            this.lblNome = new Label();
            this.txtNome = new TextBox();
            this.lblCategoria = new Label();
            this.cboCategoria = new ComboBox();
            this.lblPrecoVenda = new Label();
            this.txtPrecoVenda = new TextBox();
            this.lblEstoqueMinimo = new Label();
            this.numEstoqueMinimo = new NumericUpDown();
            this.lblEstoqueInicial = new Label();
            this.numEstoqueInicial = new NumericUpDown();
            this.lblDescricao = new Label();
            this.txtDescricao = new TextBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.lblPesquisa = new Label();
            this.txtPesquisa = new TextBox();
            this.lblFiltroCategoria = new Label();
            this.cboFiltroCategoria = new ComboBox();
            this.btnPesquisar = new Button();
            this.dgvProdutos = new DataGridView();

            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoqueMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoqueInicial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(420, 30);
            this.lblTitulo.Text = "Gerenciamento de Produtos";

            // grpDados
            this.grpDados.Controls.Add(this.btnExcluir);
            this.grpDados.Controls.Add(this.btnSalvar);
            this.grpDados.Controls.Add(this.btnNovo);
            this.grpDados.Controls.Add(this.txtDescricao);
            this.grpDados.Controls.Add(this.lblDescricao);
            this.grpDados.Controls.Add(this.numEstoqueInicial);
            this.grpDados.Controls.Add(this.lblEstoqueInicial);
            this.grpDados.Controls.Add(this.numEstoqueMinimo);
            this.grpDados.Controls.Add(this.lblEstoqueMinimo);
            this.grpDados.Controls.Add(this.txtPrecoVenda);
            this.grpDados.Controls.Add(this.lblPrecoVenda);
            this.grpDados.Controls.Add(this.cboCategoria);
            this.grpDados.Controls.Add(this.lblCategoria);
            this.grpDados.Controls.Add(this.txtNome);
            this.grpDados.Controls.Add(this.lblNome);
            this.grpDados.Controls.Add(this.txtCodigoBarras);
            this.grpDados.Controls.Add(this.lblCodigoBarras);
            this.grpDados.Controls.Add(this.txtId);
            this.grpDados.Controls.Add(this.lblId);
            this.grpDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpDados.Location = new Point(20, 52);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new Size(920, 210);
            this.grpDados.TabIndex = 0;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados do Produto";

            // lblId & txtId
            this.lblId.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblId.Location = new Point(16, 26);
            this.lblId.Size = new Size(55, 18);
            this.lblId.Text = "Código";

            this.txtId.Font = new Font("Segoe UI", 9.5F);
            this.txtId.Location = new Point(16, 46);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.BackColor = Color.FromArgb(238, 242, 246);
            this.txtId.Size = new Size(70, 24);

            // lblCodigoBarras & txtCodigoBarras
            this.lblCodigoBarras.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCodigoBarras.Location = new Point(98, 26);
            this.lblCodigoBarras.Size = new Size(125, 18);
            this.lblCodigoBarras.Text = "Código de Barras";

            this.txtCodigoBarras.Font = new Font("Segoe UI", 9.5F);
            this.txtCodigoBarras.Location = new Point(98, 46);
            this.txtCodigoBarras.Name = "txtCodigoBarras";
            this.txtCodigoBarras.Size = new Size(155, 24);

            // lblNome & txtNome
            this.lblNome.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblNome.Location = new Point(265, 26);
            this.lblNome.Size = new Size(150, 18);
            this.lblNome.Text = "Nome do Produto *";

            this.txtNome.Font = new Font("Segoe UI", 9.5F);
            this.txtNome.Location = new Point(265, 46);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new Size(340, 24);

            // lblCategoria & cboCategoria
            this.lblCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCategoria.Location = new Point(618, 26);
            this.lblCategoria.Size = new Size(120, 18);
            this.lblCategoria.Text = "Categoria *";

            this.cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCategoria.Font = new Font("Segoe UI", 9.5F);
            this.cboCategoria.Location = new Point(618, 46);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new Size(282, 25);

            // lblPrecoVenda & txtPrecoVenda
            this.lblPrecoVenda.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblPrecoVenda.Location = new Point(16, 80);
            this.lblPrecoVenda.Size = new Size(115, 18);
            this.lblPrecoVenda.Text = "Preço Venda (R$) *";

            this.txtPrecoVenda.Font = new Font("Segoe UI", 9.5F);
            this.txtPrecoVenda.Location = new Point(16, 100);
            this.txtPrecoVenda.Name = "txtPrecoVenda";
            this.txtPrecoVenda.Size = new Size(125, 24);

            // lblEstoqueMinimo & numEstoqueMinimo
            this.lblEstoqueMinimo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEstoqueMinimo.Location = new Point(155, 80);
            this.lblEstoqueMinimo.Size = new Size(115, 18);
            this.lblEstoqueMinimo.Text = "Estoque Mínimo *";

            this.numEstoqueMinimo.Font = new Font("Segoe UI", 9.5F);
            this.numEstoqueMinimo.Location = new Point(155, 100);
            this.numEstoqueMinimo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numEstoqueMinimo.Name = "numEstoqueMinimo";
            this.numEstoqueMinimo.Size = new Size(105, 24);
            this.numEstoqueMinimo.Value = new decimal(new int[] { 5, 0, 0, 0 });

            // lblEstoqueInicial & numEstoqueInicial
            this.lblEstoqueInicial.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEstoqueInicial.Location = new Point(275, 80);
            this.lblEstoqueInicial.Size = new Size(115, 18);
            this.lblEstoqueInicial.Text = "Estoque Inicial";

            this.numEstoqueInicial.Font = new Font("Segoe UI", 9.5F);
            this.numEstoqueInicial.Location = new Point(275, 100);
            this.numEstoqueInicial.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numEstoqueInicial.Name = "numEstoqueInicial";
            this.numEstoqueInicial.Size = new Size(105, 24);

            // lblDescricao & txtDescricao
            this.lblDescricao.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblDescricao.Location = new Point(395, 80);
            this.lblDescricao.Size = new Size(120, 18);
            this.lblDescricao.Text = "Descrição";

            this.txtDescricao.Font = new Font("Segoe UI", 9.5F);
            this.txtDescricao.Location = new Point(395, 100);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new Size(505, 24);

            // btnNovo
            this.btnNovo.BackColor = Color.FromArgb(100, 116, 139);
            this.btnNovo.FlatStyle = FlatStyle.Flat;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.ForeColor = Color.White;
            this.btnNovo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnNovo.Location = new Point(16, 154);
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
            this.btnSalvar.Location = new Point(142, 154);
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
            this.btnExcluir.Location = new Point(268, 154);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new Size(115, 34);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new EventHandler(this.btnExcluir_Click);

            // Pesquisa
            this.lblPesquisa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPesquisa.Location = new Point(20, 278);
            this.lblPesquisa.Size = new Size(65, 22);
            this.lblPesquisa.Text = "Buscar:";

            this.txtPesquisa.Font = new Font("Segoe UI", 9.5F);
            this.txtPesquisa.Location = new Point(90, 275);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new Size(250, 24);
            this.txtPesquisa.TextChanged += new EventHandler(this.txtPesquisa_TextChanged);

            this.lblFiltroCategoria.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFiltroCategoria.Location = new Point(355, 278);
            this.lblFiltroCategoria.Size = new Size(85, 22);
            this.lblFiltroCategoria.Text = "Categoria:";

            this.cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboFiltroCategoria.Font = new Font("Segoe UI", 9.5F);
            this.cboFiltroCategoria.Location = new Point(445, 275);
            this.cboFiltroCategoria.Name = "cboFiltroCategoria";
            this.cboFiltroCategoria.Size = new Size(210, 25);
            this.cboFiltroCategoria.SelectedIndexChanged += new EventHandler(this.cboFiltroCategoria_SelectedIndexChanged);

            this.btnPesquisar.BackColor = Color.FromArgb(35, 78, 122);
            this.btnPesquisar.FlatStyle = FlatStyle.Flat;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.ForeColor = Color.White;
            this.btnPesquisar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPesquisar.Location = new Point(668, 274);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new Size(100, 27);
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new EventHandler(this.btnPesquisar_Click);

            // dgvProdutos
            this.dgvProdutos.AllowUserToAddRows = false;
            this.dgvProdutos.AllowUserToDeleteRows = false;
            this.dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProdutos.BackgroundColor = Color.White;
            this.dgvProdutos.Location = new Point(20, 314);
            this.dgvProdutos.MultiSelect = false;
            this.dgvProdutos.Name = "dgvProdutos";
            this.dgvProdutos.ReadOnly = true;
            this.dgvProdutos.RowHeadersVisible = false;
            this.dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProdutos.Size = new Size(920, 235);
            this.dgvProdutos.CellClick += new DataGridViewCellEventHandler(this.dgvProdutos_CellClick);

            // FrmProdutos
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(960, 568);
            this.Controls.Add(this.dgvProdutos);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.cboFiltroCategoria);
            this.Controls.Add(this.lblFiltroCategoria);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmProdutos";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Produtos - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmProdutos_Load);

            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoqueMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoqueInicial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}