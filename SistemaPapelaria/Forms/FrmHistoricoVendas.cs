using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;
using SistemaPapelaria.Utils;

namespace SistemaPapelaria.Forms
{
    public partial class FrmHistoricoVendas : Form
    {
        private readonly VendaDAO _vendaDAO;

        public FrmHistoricoVendas()
        {
            InitializeComponent();
            _vendaDAO = new VendaDAO();
            CriarBotoesExportacao();
        }

        private void CriarBotoesExportacao()
        {
            Button btnExportarExcel = new Button
            {
                Name = "btnExportarExcel",
                Text = "Exportar Excel",
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(120, 28),
                Location = new Point(710, 186),
                UseVisualStyleBackColor = false
            };
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.Click += btnExportarExcel_Click;

            Button btnExportarPdf = new Button
            {
                Name = "btnExportarPdf",
                Text = "Exportar PDF",
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(120, 28),
                Location = new Point(840, 186),
                UseVisualStyleBackColor = false
            };
            btnExportarPdf.FlatAppearance.BorderSize = 0;
            btnExportarPdf.Click += btnExportarPdf_Click;

            this.Controls.Add(btnExportarExcel);
            this.Controls.Add(btnExportarPdf);
            btnExportarExcel.BringToFront();
            btnExportarPdf.BringToFront();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportadorRelatorios.ExportarDataGridViewParaCsv(dgvVendas, "Historico_Vendas");
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            string resumo = lblQtdVendas.Text + "  |  " + lblFaturamentoTotal.Text + "  |  " + lblTicketMedio.Text;
            ExportadorRelatorios.ExportarDataGridViewParaPdf(
                dgvVendas,
                "Relatório de Histórico de Vendas",
                resumo,
                "Historico_Vendas");
        }

        private void FrmHistoricoVendas_Load(object sender, EventArgs e)
        {
            dtpDataInicio.Value = DateTime.Today.AddDays(-30);
            dtpDataFim.Value = DateTime.Today;
            CarregarVendas();
        }

        private void CarregarVendas()
        {
            if (dtpDataInicio.Value.Date > dtpDataFim.Value.Date)
            {
                MessageBox.Show("A data inicial não pode ser maior que a data final.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<Venda> vendas = _vendaDAO.ListarVendas(dtpDataInicio.Value, dtpDataFim.Value, txtCliente.Text);

                dgvVendas.DataSource = null;
                dgvVendas.DataSource = vendas;

                if (dgvVendas.Columns["IdVenda"] != null)
                {
                    dgvVendas.Columns["IdVenda"].HeaderText = "Venda #";
                    dgvVendas.Columns["IdVenda"].FillWeight = 55;
                }
                if (dgvVendas.Columns["DataVenda"] != null)
                {
                    dgvVendas.Columns["DataVenda"].HeaderText = "Data / Hora";
                    dgvVendas.Columns["DataVenda"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvVendas.Columns["DataVenda"].FillWeight = 100;
                }
                if (dgvVendas.Columns["NomeCliente"] != null)
                {
                    dgvVendas.Columns["NomeCliente"].HeaderText = "Cliente";
                    dgvVendas.Columns["NomeCliente"].FillWeight = 150;
                }
                if (dgvVendas.Columns["NomeUsuario"] != null)
                {
                    dgvVendas.Columns["NomeUsuario"].HeaderText = "Operador";
                    dgvVendas.Columns["NomeUsuario"].FillWeight = 95;
                }
                if (dgvVendas.Columns["FormaPagamento"] != null)
                {
                    dgvVendas.Columns["FormaPagamento"].HeaderText = "Pagamento";
                    dgvVendas.Columns["FormaPagamento"].FillWeight = 95;
                }
                if (dgvVendas.Columns["ValorTotal"] != null)
                {
                    dgvVendas.Columns["ValorTotal"].HeaderText = "Valor Total";
                    dgvVendas.Columns["ValorTotal"].DefaultCellStyle.Format = "C2";
                    dgvVendas.Columns["ValorTotal"].FillWeight = 80;
                }
                if (dgvVendas.Columns["Status"] != null)
                {
                    dgvVendas.Columns["Status"].HeaderText = "Status";
                    dgvVendas.Columns["Status"].FillWeight = 70;
                }
                if (dgvVendas.Columns["IdCliente"] != null) dgvVendas.Columns["IdCliente"].Visible = false;
                if (dgvVendas.Columns["IdUsuario"] != null) dgvVendas.Columns["IdUsuario"].Visible = false;

                AtualizarResumo(vendas);

                if (vendas.Count > 0)
                {
                    CarregarItensDaVenda(vendas[0].IdVenda);
                }
                else
                {
                    dgvItensVenda.DataSource = null;
                    lblItensTitulo.Text = "Itens da Venda Selecionada";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar histórico de vendas:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtualizarResumo(List<Venda> vendas)
        {
            CultureInfo ptBr = new CultureInfo("pt-BR");
            int qtd = vendas.Count;
            decimal faturamento = 0;

            foreach (Venda v in vendas)
            {
                faturamento += v.ValorTotal;
            }

            decimal ticketMedio = qtd > 0 ? (faturamento / qtd) : 0;

            lblQtdVendas.Text = "Vendas no Período: " + qtd;
            lblFaturamentoTotal.Text = "Faturamento Total: " + faturamento.ToString("C2", ptBr);
            lblTicketMedio.Text = "Ticket Médio: " + ticketMedio.ToString("C2", ptBr);
        }

        private void CarregarItensDaVenda(int idVenda)
        {
            try
            {
                List<ItemVenda> itens = _vendaDAO.ListarItensVenda(idVenda);
                dgvItensVenda.DataSource = null;
                dgvItensVenda.DataSource = itens;

                lblItensTitulo.Text = "Itens da Venda #" + idVenda;

                if (dgvItensVenda.Columns["IdProduto"] != null)
                {
                    dgvItensVenda.Columns["IdProduto"].HeaderText = "Cód. Prod.";
                    dgvItensVenda.Columns["IdProduto"].FillWeight = 55;
                }
                if (dgvItensVenda.Columns["NomeProduto"] != null)
                {
                    dgvItensVenda.Columns["NomeProduto"].HeaderText = "Produto";
                    dgvItensVenda.Columns["NomeProduto"].FillWeight = 190;
                }
                if (dgvItensVenda.Columns["Quantidade"] != null)
                {
                    dgvItensVenda.Columns["Quantidade"].HeaderText = "Qtd";
                    dgvItensVenda.Columns["Quantidade"].FillWeight = 55;
                }
                if (dgvItensVenda.Columns["PrecoUnitario"] != null)
                {
                    dgvItensVenda.Columns["PrecoUnitario"].HeaderText = "Preço Unit.";
                    dgvItensVenda.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                    dgvItensVenda.Columns["PrecoUnitario"].FillWeight = 80;
                }
                if (dgvItensVenda.Columns["Subtotal"] != null)
                {
                    dgvItensVenda.Columns["Subtotal"].HeaderText = "Subtotal";
                    dgvItensVenda.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
                    dgvItensVenda.Columns["Subtotal"].FillWeight = 80;
                }
                if (dgvItensVenda.Columns["IdItemVenda"] != null) dgvItensVenda.Columns["IdItemVenda"].Visible = false;
                if (dgvItensVenda.Columns["IdVenda"] != null) dgvItensVenda.Columns["IdVenda"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar itens da venda:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVendas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVendas.Rows[e.RowIndex].DataBoundItem is Venda selecionada)
            {
                CarregarItensDaVenda(selecionada.IdVenda);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarVendas();
        }

        private void btnLimparFiltros_Click(object sender, EventArgs e)
        {
            dtpDataInicio.Value = DateTime.Today.AddDays(-30);
            dtpDataFim.Value = DateTime.Today;
            txtCliente.Clear();
            CarregarVendas();
        }
    }
}