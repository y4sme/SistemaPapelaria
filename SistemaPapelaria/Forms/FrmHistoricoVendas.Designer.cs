using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.Forms
{
    partial class FrmHistoricoVendas
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpFiltros;
        private Label lblDataInicio;
        private DateTimePicker dtpDataInicio;
        private Label lblDataFim;
        private DateTimePicker dtpDataFim;
        private Label lblCliente;
        private TextBox txtCliente;
        private Button btnFiltrar;
        private Button btnLimparFiltros;
        private Panel pnlResumo;
        private Label lblQtdVendas;
        private Label lblFaturamentoTotal;
        private Label lblTicketMedio;
        private Label lblVendasTitulo;
        private DataGridView dgvVendas;
        private Label lblItensTitulo;
        private DataGridView dgvItensVenda;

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
            this.grpFiltros = new GroupBox();
            this.lblDataInicio = new Label();
            this.dtpDataInicio = new DateTimePicker();
            this.lblDataFim = new Label();
            this.dtpDataFim = new DateTimePicker();
            this.lblCliente = new Label();
            this.txtCliente = new TextBox();
            this.btnFiltrar = new Button();
            this.btnLimparFiltros = new Button();
            this.pnlResumo = new Panel();
            this.lblQtdVendas = new Label();
            this.lblFaturamentoTotal = new Label();
            this.lblTicketMedio = new Label();
            this.lblVendasTitulo = new Label();
            this.dgvVendas = new DataGridView();
            this.lblItensTitulo = new Label();
            this.dgvItensVenda = new DataGridView();

            this.grpFiltros.SuspendLayout();
            this.pnlResumo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVendas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensVenda)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTitulo.Location = new Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(460, 28);
            this.lblTitulo.Text = "Histórico e Relatório de Vendas";

            // grpFiltros
            this.grpFiltros.Controls.Add(this.btnLimparFiltros);
            this.grpFiltros.Controls.Add(this.btnFiltrar);
            this.grpFiltros.Controls.Add(this.txtCliente);
            this.grpFiltros.Controls.Add(this.lblCliente);
            this.grpFiltros.Controls.Add(this.dtpDataFim);
            this.grpFiltros.Controls.Add(this.lblDataFim);
            this.grpFiltros.Controls.Add(this.dtpDataInicio);
            this.grpFiltros.Controls.Add(this.lblDataInicio);
            this.grpFiltros.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpFiltros.Location = new Point(20, 46);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Size = new Size(940, 82);
            this.grpFiltros.TabIndex = 0;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros de Consulta";

            // lblDataInicio & dtpDataInicio
            this.lblDataInicio.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblDataInicio.Location = new Point(16, 24);
            this.lblDataInicio.Size = new Size(90, 18);
            this.lblDataInicio.Text = "Data Inicial";

            this.dtpDataInicio.Font = new Font("Segoe UI", 9.5F);
            this.dtpDataInicio.Format = DateTimePickerFormat.Short;
            this.dtpDataInicio.Location = new Point(16, 44);
            this.dtpDataInicio.Name = "dtpDataInicio";
            this.dtpDataInicio.Size = new Size(120, 24);

            // lblDataFim & dtpDataFim
            this.lblDataFim.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblDataFim.Location = new Point(150, 24);
            this.lblDataFim.Size = new Size(90, 18);
            this.lblDataFim.Text = "Data Final";

            this.dtpDataFim.Font = new Font("Segoe UI", 9.5F);
            this.dtpDataFim.Format = DateTimePickerFormat.Short;
            this.dtpDataFim.Location = new Point(150, 44);
            this.dtpDataFim.Name = "dtpDataFim";
            this.dtpDataFim.Size = new Size(120, 24);

            // lblCliente & txtCliente
            this.lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCliente.Location = new Point(286, 24);
            this.lblCliente.Size = new Size(150, 18);
            this.lblCliente.Text = "Cliente";

            this.txtCliente.Font = new Font("Segoe UI", 9.5F);
            this.txtCliente.Location = new Point(286, 44);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new Size(340, 24);

            // btnFiltrar
            this.btnFiltrar.BackColor = Color.FromArgb(24, 58, 92);
            this.btnFiltrar.FlatStyle = FlatStyle.Flat;
            this.btnFiltrar.FlatAppearance.BorderSize = 0;
            this.btnFiltrar.ForeColor = Color.White;
            this.btnFiltrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnFiltrar.Location = new Point(645, 40);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new Size(130, 30);
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new EventHandler(this.btnFiltrar_Click);

            // btnLimparFiltros
            this.btnLimparFiltros.BackColor = Color.FromArgb(100, 116, 139);
            this.btnLimparFiltros.FlatStyle = FlatStyle.Flat;
            this.btnLimparFiltros.FlatAppearance.BorderSize = 0;
            this.btnLimparFiltros.ForeColor = Color.White;
            this.btnLimparFiltros.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLimparFiltros.Location = new Point(785, 40);
            this.btnLimparFiltros.Name = "btnLimparFiltros";
            this.btnLimparFiltros.Size = new Size(135, 30);
            this.btnLimparFiltros.Text = "Limpar Filtros";
            this.btnLimparFiltros.UseVisualStyleBackColor = false;
            this.btnLimparFiltros.Click += new EventHandler(this.btnLimparFiltros_Click);

            // pnlResumo
            this.pnlResumo.BackColor = Color.White;
            this.pnlResumo.BorderStyle = BorderStyle.FixedSingle;
            this.pnlResumo.Controls.Add(this.lblTicketMedio);
            this.pnlResumo.Controls.Add(this.lblFaturamentoTotal);
            this.pnlResumo.Controls.Add(this.lblQtdVendas);
            this.pnlResumo.Location = new Point(20, 138);
            this.pnlResumo.Name = "pnlResumo";
            this.pnlResumo.Size = new Size(940, 44);

            this.lblQtdVendas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblQtdVendas.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblQtdVendas.Location = new Point(16, 11);
            this.lblQtdVendas.Size = new Size(250, 22);
            this.lblQtdVendas.Text = "Vendas no Período: 0";

            this.lblFaturamentoTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblFaturamentoTotal.ForeColor = Color.FromArgb(21, 128, 61);
            this.lblFaturamentoTotal.Location = new Point(310, 11);
            this.lblFaturamentoTotal.Size = new Size(320, 22);
            this.lblFaturamentoTotal.Text = "Faturamento Total: R$ 0,00";

            this.lblTicketMedio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTicketMedio.ForeColor = Color.FromArgb(24, 58, 92);
            this.lblTicketMedio.Location = new Point(660, 11);
            this.lblTicketMedio.Size = new Size(260, 22);
            this.lblTicketMedio.Text = "Ticket Médio: R$ 0,00";

            // lblVendasTitulo & dgvVendas
            this.lblVendasTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblVendasTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblVendasTitulo.Location = new Point(20, 192);
            this.lblVendasTitulo.Size = new Size(450, 20);
            this.lblVendasTitulo.Text = "Vendas Realizadas (clique em uma venda para ver os itens)";

            this.dgvVendas.AllowUserToAddRows = false;
            this.dgvVendas.AllowUserToDeleteRows = false;
            this.dgvVendas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVendas.BackgroundColor = Color.White;
            this.dgvVendas.Location = new Point(20, 214);
            this.dgvVendas.MultiSelect = false;
            this.dgvVendas.Name = "dgvVendas";
            this.dgvVendas.ReadOnly = true;
            this.dgvVendas.RowHeadersVisible = false;
            this.dgvVendas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvVendas.Size = new Size(940, 185);
            this.dgvVendas.CellClick += new DataGridViewCellEventHandler(this.dgvVendas_CellClick);

            // lblItensTitulo & dgvItensVenda
            this.lblItensTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblItensTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblItensTitulo.Location = new Point(20, 408);
            this.lblItensTitulo.Size = new Size(450, 20);
            this.lblItensTitulo.Text = "Itens da Venda Selecionada";

            this.dgvItensVenda.AllowUserToAddRows = false;
            this.dgvItensVenda.AllowUserToDeleteRows = false;
            this.dgvItensVenda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItensVenda.BackgroundColor = Color.White;
            this.dgvItensVenda.Location = new Point(20, 430);
            this.dgvItensVenda.MultiSelect = false;
            this.dgvItensVenda.Name = "dgvItensVenda";
            this.dgvItensVenda.ReadOnly = true;
            this.dgvItensVenda.RowHeadersVisible = false;
            this.dgvItensVenda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItensVenda.Size = new Size(940, 155);

            // FrmHistoricoVendas
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(980, 602);
            this.Controls.Add(this.dgvItensVenda);
            this.Controls.Add(this.lblItensTitulo);
            this.Controls.Add(this.dgvVendas);
            this.Controls.Add(this.lblVendasTitulo);
            this.Controls.Add(this.pnlResumo);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmHistoricoVendas";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Histórico e Relatórios de Vendas - Sistema Papelaria";
            this.Load += new EventHandler(this.FrmHistoricoVendas_Load);

            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            this.pnlResumo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVendas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensVenda)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}