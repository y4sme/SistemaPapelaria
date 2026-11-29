using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SistemaPapelaria.Utils
{
    public static class ExportadorRelatorios
    {
        public static void ExportarDataGridViewParaCsv(DataGridView grid, string nomeSugerido)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Não há dados na grade para exportar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Arquivo CSV / Excel (*.csv)|*.csv";
                sfd.FileName = nomeSugerido + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
                sfd.Title = "Exportar para Excel";

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    StringBuilder sb = new StringBuilder();
                    string separador = ";";

                    bool primeiraColunaCabecalho = true;
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (!grid.Columns[i].Visible)
                        {
                            continue;
                        }

                        if (!primeiraColunaCabecalho)
                        {
                            sb.Append(separador);
                        }
                        primeiraColunaCabecalho = false;

                        sb.Append(EscaparCampoCsv(grid.Columns[i].HeaderText));
                    }
                    sb.AppendLine();

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow)
                        {
                            continue;
                        }

                        bool primeiraColuna = true;
                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            if (!grid.Columns[i].Visible)
                            {
                                continue;
                            }

                            if (!primeiraColuna)
                            {
                                sb.Append(separador);
                            }
                            primeiraColuna = false;

                            string textoFormatado = FormatarCelula(grid.Columns[i], row.Cells[i].Value);
                            sb.Append(EscaparCampoCsv(textoFormatado));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show(
                        "Excel (.csv) exportado com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erro ao exportar para Excel:\n" + ex.Message,
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        public static void ExportarDataGridViewParaPdf(
            DataGridView grid,
            string tituloRelatorio,
            string resumoLinha,
            string nomeSugerido)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Não há dados na grade para exportar em PDF.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!ImpressoraPdfDisponivel())
            {
                MessageBox.Show(
                    "A impressora 'Microsoft Print to PDF' não foi encontrada neste Windows.",
                    "PDF indisponível",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Arquivo PDF (*.pdf)|*.pdf";
                sfd.FileName = nomeSugerido + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
                sfd.Title = "Exportar para PDF";

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    List<int> indicesColunas = new List<int>();
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (grid.Columns[i].Visible)
                        {
                            indicesColunas.Add(i);
                        }
                    }

                    if (indicesColunas.Count == 0)
                    {
                        MessageBox.Show("Nenhuma coluna visível para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int linhaAtual = 0;
                    PrintDocument doc = new PrintDocument();
                    doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    doc.PrinterSettings.PrintToFile = true;
                    doc.PrinterSettings.PrintFileName = sfd.FileName;
                    doc.PrintController = new StandardPrintController();

                    Font fonteTitulo = new Font("Segoe UI", 14F, FontStyle.Bold);
                    Font fonteSub = new Font("Segoe UI", 9F, FontStyle.Regular);
                    Font fonteResumo = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    Font fonteCab = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                    Font fonteLinha = new Font("Segoe UI", 8.5F, FontStyle.Regular);

                    doc.PrintPage += delegate (object sender, PrintPageEventArgs e)
                    {
                        float x = e.MarginBounds.Left;
                        float y = e.MarginBounds.Top;
                        float larguraTotal = e.MarginBounds.Width;

                        e.Graphics.DrawString(tituloRelatorio, fonteTitulo, Brushes.Black, x, y);
                        y += 28;

                        string subtexto = "Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                        e.Graphics.DrawString(subtexto, fonteSub, Brushes.DimGray, x, y);
                        y += 20;

                        if (!string.IsNullOrWhiteSpace(resumoLinha))
                        {
                            e.Graphics.DrawString(resumoLinha, fonteResumo, Brushes.DarkSlateBlue, x, y);
                            y += 24;
                        }

                        float larguraColuna = larguraTotal / indicesColunas.Count;
                        float alturaLinha = 22f;

                        // Cabeçalho da tabela
                        float colX = x;
                        for (int c = 0; c < indicesColunas.Count; c++)
                        {
                            int colIdx = indicesColunas[c];
                            RectangleF rectCab = new RectangleF(colX, y, larguraColuna, alturaLinha);
                            e.Graphics.FillRectangle(Brushes.LightGray, rectCab);
                            e.Graphics.DrawRectangle(Pens.Gray, rectCab.X, rectCab.Y, rectCab.Width, rectCab.Height);
                            e.Graphics.DrawString(
                                grid.Columns[colIdx].HeaderText,
                                fonteCab,
                                Brushes.Black,
                                new RectangleF(colX + 3, y + 3, larguraColuna - 6, alturaLinha - 4));
                            colX += larguraColuna;
                        }
                        y += alturaLinha;

                        // Linhas
                        while (linhaAtual < grid.Rows.Count)
                        {
                            DataGridViewRow row = grid.Rows[linhaAtual];
                            if (row.IsNewRow)
                            {
                                linhaAtual++;
                                continue;
                            }

                            if (y + alturaLinha > e.MarginBounds.Bottom)
                            {
                                e.HasMorePages = true;
                                return;
                            }

                            colX = x;
                            for (int c = 0; c < indicesColunas.Count; c++)
                            {
                                int colIdx = indicesColunas[c];
                                string texto = FormatarCelula(grid.Columns[colIdx], row.Cells[colIdx].Value);
                                RectangleF rectCell = new RectangleF(colX, y, larguraColuna, alturaLinha);
                                e.Graphics.DrawRectangle(Pens.Silver, rectCell.X, rectCell.Y, rectCell.Width, rectCell.Height);
                                e.Graphics.DrawString(
                                    texto,
                                    fonteLinha,
                                    Brushes.Black,
                                    new RectangleF(colX + 3, y + 3, larguraColuna - 6, alturaLinha - 4));
                                colX += larguraColuna;
                            }

                            y += alturaLinha;
                            linhaAtual++;
                        }

                        e.HasMorePages = false;
                        linhaAtual = 0;
                    };

                    doc.Print();

                    fonteTitulo.Dispose();
                    fonteSub.Dispose();
                    fonteResumo.Dispose();
                    fonteCab.Dispose();
                    fonteLinha.Dispose();

                    MessageBox.Show(
                        "PDF exportado com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erro ao exportar para PDF:\n" + ex.Message,
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private static bool ImpressoraPdfDisponivel()
        {
            foreach (string impressora in PrinterSettings.InstalledPrinters)
            {
                if (string.Equals(impressora, "Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static string FormatarCelula(DataGridViewColumn coluna, object valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return string.Empty;
            }

            string formato = coluna.DefaultCellStyle != null ? coluna.DefaultCellStyle.Format : string.Empty;

            if (!string.IsNullOrWhiteSpace(formato) && valor is IFormattable)
            {
                return ((IFormattable)valor).ToString(formato, null);
            }

            return valor.ToString();
        }

        private static string EscaparCampoCsv(string campo)
        {
            if (string.IsNullOrEmpty(campo))
            {
                return "";
            }

            string limpo = campo.Replace("\"", "\"\"");
            if (limpo.Contains(";") || limpo.Contains("\"") || limpo.Contains("\n") || limpo.Contains("\r"))
            {
                return "\"" + limpo + "\"";
            }

            return limpo;
        }
    }
}