using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmVenda
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpCabecalho;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblFormaPagamento;
        private ComboBox cboFormaPagamento;
        private GroupBox grpItem;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblEstoqueDisp;
        private TextBox txtEstoqueDisp;
        private Label lblPrecoUnit;
        private TextBox txtPrecoUnit;
        private Label lblQuantidade;
        private NumericUpDown numQuantidade;
        private Button btnAdicionarItem;
        private Button btnRemoverItem;
        private DataGridView dgvItens;
        private Label lblTotal;
        private Button btnFinalizarVenda;
        private Button btnLimparVenda;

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
            this.grpCabecalho = new GroupBox();
            this.lblCliente = new Label();
            this.cboCliente = new ComboBox();
            this.lblFormaPagamento = new Label();
            this.cboFormaPagamento = new ComboBox();
            this.grpItem = new GroupBox();
            this.lblProduto = new Label();
            this.cboProduto = new ComboBox();
            this.lblEstoqueDisp = new Label();
            this.txtEstoqueDisp = new TextBox();
            this.lblPrecoUnit = new Label();
            this.txtPrecoUnit = new TextBox();
            this.lblQuantidade = new Label();
            this.numQuantidade = new NumericUpDown();
            this.btnAdicionarItem = new Button();
            this.btnRemoverItem = new Button();
            this.dgvItens = new DataGridView();
            this.lblTotal = new Label();
            this.btnFinalizarVenda = new Button();
            this.btnLimparVenda = new Button();

            this.grpCabecalho.SuspendLayout();
            this.grpItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(420, 28);
            this.lblTitulo.Text = "Registro de Venda";

            // grpCabecalho
            this.grpCabecalho.Controls.Add(this.cboFormaPagamento);
            this.grpCabecalho.Controls.Add(this.lblFormaPagamento);
            this.grpCabecalho.Controls.Add(this.cboCliente);
            this.grpCabecalho.Controls.Add(this.lblCliente);
            this.grpCabecalho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpCabecalho.Location = new Point(20, 45);
            this.grpCabecalho.Name = "grpCabecalho";
            this.grpCabecalho.Size = new Size(920, 76);
            this.grpCabecalho.TabIndex = 0;
            this.grpCabecalho.TabStop = false;
            this.grpCabecalho.Text = "Dados da Venda";

            // lblCliente & cboCliente
            this.lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCliente.Location = new Point(16, 24);
            this.lblCliente.Size = new Size(100, 18);
            this.lblCliente.Text = "Cliente";

            this.cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCliente.Font = new Font("Segoe UI", 9.5F);
            this.cboCliente.Location = new Point(16, 44);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new Size(430, 25);

            // lblFormaPagamento & cboFormaPagamento
            this.lblFormaPagamento.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblFormaPagamento.Location = new Point(470, 24);
            this.lblFormaPagamento.Size = new Size(160, 18);
            this.lblFormaPagamento.Text = "Forma de Pagamento *";

            this.cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboFormaPagamento.Font = new Font("Segoe UI", 9.5F);
            this.cboFormaPagamento.Items.AddRange(new object[] { "DINHEIRO", "PIX", "CARTAO_CREDITO", "CARTAO_DEBITO" });
            this.cboFormaPagamento.Location = new Point(470, 44);
            this.cboFormaPagamento.Name = "cboFormaPagamento";
            this.cboFormaPagamento.Size = new Size(240, 25);

            // grpItem
            this.grpItem.Controls.Add(this.btnRemoverItem);
            this.grpItem.Controls.Add(this.btnAdicionarItem);
            this.grpItem.Controls.Add(this.numQuantidade);
            this.grpItem.Controls.Add(this.lblQuantidade);
            this.grpItem.Controls.Add(this.txtPrecoUnit);
            this.grpItem.Controls.Add(this.lblPrecoUnit);
            this.grpItem.Controls.Add(this.txtEstoqueDisp);
            this.grpItem.Controls.Add(this.lblEstoqueDisp);
            this.grpItem.Controls.Add(this.cboProduto);
            this.grpItem.Controls.Add(this.lblProduto);
            this.grpItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpItem.Location = new Point(20, 130);
            this.grpItem.Name = "grpItem";
            this.grpItem.Size = new Size(920, 122);
            this.grpItem.TabIndex = 1;
            this.grpItem.TabStop = false;
            this.grpItem.Text = "Adicionar Produtos ao Carrinho";

            // lblProduto & cboProduto
            this.lblProduto.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblProduto.Location = new Point(16, 24);
            this.lblProduto.Size = new Size(100, 18);
            this.lblProduto.Text = "Produto *";

            this.cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProduto.Font = new Font("Segoe UI", 9.5F);
            this.cboProduto.Location = new Point(16, 44);
            this.cboProduto.Name = "cboProduto";
            this.cboProduto.Size = new Size(340, 25);
            this.cboProduto.SelectedIndexChanged += new EventHandler(this.cboProduto_SelectedIndexChanged);

            // lblEstoqueDisp & txtEstoqueDisp
            this.lblEstoqueDisp.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEstoqueDisp.Location = new Point(370, 24);
            this.lblEstoqueDisp.Size = new Size(85, 18);
            this.lblEstoqueDisp.Text = "Estoque Disp.";

            this.txtEstoqueDisp.BackColor = Color.FromArgb(238, 242, 246);
            this.txtEstoqueDisp.Font = new Font("Segoe UI", 9.5F);
            this.txtEstoqueDisp.Location = new Point(370, 44);
            this.txtEstoqueDisp.Name = "txtEstoqueDisp";
            this.txtEstoqueDisp.ReadOnly = true;
            this.txtEstoqueDisp.Size = new Size(85, 24);

            // lblPrecoUnit & txtPrecoUnit
            this.lblPrecoUnit.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblPrecoUnit.Location = new Point(470, 24);
            this.lblPrecoUnit.Size = new Size(100, 18);
            this.lblPrecoUnit.Text = "Preço Unit. (R$)";

            this.txtPrecoUnit.BackColor = Color.FromArgb(238, 242, 246);
            this.txtPrecoUnit.Font = new Font("Segoe UI", 9.5F);
            this.txtPrecoUnit.Location = new Point(470, 44);
            this.txtPrecoUnit.Name = "txtPrecoUnit";
            this.txtPrecoUnit.ReadOnly = true;
            this.txtPrecoUnit.Size = new Size(115, 24);

            // lblQuantidade & numQuantidade
            this.lblQuantidade.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblQuantidade.Location = new Point(600, 24);
            this.lblQuantidade.Size = new Size(95, 18);
            this.lblQuantidade.Text = "Quantidade *";

            this.numQuantidade.Font = new Font("Segoe UI", 9.5F);
            this.numQuantidade.Location = new Point(600, 44);
            this.numQuantidade.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantidade.Name = "numQuantidade";
            this.numQuantidade.Size = new Size(100, 24);
            this.numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // btnAdicionarItem
            this.btnAdicionarItem.BackColor = Color.FromArgb(24, 58, 92);
            this.btnAdicionarItem.FlatStyle = FlatStyle.Flat;
            this.btnAdicionarItem.FlatAppearance.BorderSize = 0;
            this.btnAdicionarItem.ForeColor = Color.White;
            this.btnAdicionarItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnAdicionarItem.Location = new Point(16, 78);
            this.btnAdicionarItem.Name = "btnAdicionarItem";
            this.btnAdicionarItem.Size = new Size(145, 32);
            this.btnAdicionarItem.Text = "Adicionar Item";
            this.btnAdicionarItem.UseVisualStyleBackColor = false;
            this.btnAdicionarItem.Click += new EventHandler(this.btnAdicionarItem_Click);

            // btnRemoverItem
            this.btnRemoverItem.BackColor = Color.FromArgb(185, 28, 28);
            this.btnRemoverItem.FlatStyle = FlatStyle.Flat;
            this.btnRemoverItem.FlatAppearance.BorderSize = 0;
            this.btnRemoverItem.ForeColor = Color.White;
            this.btnRemoverItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRemoverItem.Location = new Point(172, 78);
            this.btnRemoverItem.Name = "btnRemoverItem";
            this.btnRemoverItem.Size = new Size(145, 32);
            this.btnRemoverItem.Text = "Remover Item";
            this.btnRemoverItem.UseVisualStyleBackColor = false;
            this.btnRemoverItem.Click += new EventHandler(this.btnRemoverItem_Click);

            // dgvItens
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItens.BackgroundColor = Color.White;
            this.dgvItens.Location = new Point(20, 264);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.RowHeadersVisible = false;
            this.dgvItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new Size(920, 210);

            // lblTotal
            this.lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTotal.Location = new Point(20, 488);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new Size(360, 32);
            this.lblTotal.Text = "Total da Venda: R$ 0,00";

            // btnFinalizarVenda
            this.btnFinalizarVenda.BackColor = Color.FromArgb(21, 128, 61);
            this.btnFinalizarVenda.FlatStyle = FlatStyle.Flat;
            this.btnFinalizarVenda.FlatAppearance.BorderSize = 0;
            this.btnFinalizarVenda.ForeColor = Color.White;
            this.btnFinalizarVenda.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnFinalizarVenda.Location = new Point(620, 486);
            this.btnFinalizarVenda.Name = "btnFinalizarVenda";
            this.btnFinalizarVenda.Size = new Size(185, 38);
            this.btnFinalizarVenda.Text = "Finalizar Venda";
            this.btnFinalizarVenda.UseVisualStyleBackColor = false;
            this.btnFinalizarVenda.Click += new EventHandler(this.btnFinalizarVenda_Click);

            // btnLimparVenda
            this.btnLimparVenda.BackColor = Color.FromArgb(100, 116, 139);
            this.btnLimparVenda.FlatStyle = FlatStyle.Flat;
            this.btnLimparVenda.FlatAppearance.BorderSize = 0;
            this.btnLimparVenda.ForeColor = Color.White;
            this.btnLimparVenda.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLimparVenda.Location = new Point(815, 486);
            this.btnLimparVenda.Name = "btnLimparVenda";
            this.btnLimparVenda.Size = new Size(125, 38);
            this.btnLimparVenda.Text = "Limpar";
            this.btnLimparVenda.UseVisualStyleBackColor = false;
            this.btnLimparVenda.Click += new EventHandler(this.btnLimparVenda_Click);

            // FrmVenda
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(960, 540);
            this.Controls.Add(this.btnLimparVenda);
            this.Controls.Add(this.btnFinalizarVenda);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvItens);
            this.Controls.Add(this.grpItem);
            this.Controls.Add(this.grpCabecalho);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmVenda";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Registrar Venda - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmVenda_Load);

            this.grpCabecalho.ResumeLayout(false);
            this.grpItem.ResumeLayout(false);
            this.grpItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}