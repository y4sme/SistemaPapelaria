using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class VendaDAO
    {
        private readonly Conexao.Conexao _conexao;

        public VendaDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public int RegistrarVenda(Venda venda)
        {
            if (venda == null || venda.Itens == null || venda.Itens.Count == 0)
            {
                throw new Exception("Adicione pelo menos um item à venda.");
            }

            const string sqlVenda = @"
                INSERT INTO vendas (id_cliente, id_usuario, valor_total, forma_pagamento, status_venda)
                VALUES (@id_cliente, @id_usuario, @valor_total, @forma_pagamento, 'CONCLUIDA');
                SELECT LAST_INSERT_ID();";

            const string sqlSaldo = @"
                SELECT COALESCE(quantidade_atual, 0)
                FROM estoque
                WHERE id_produto = @id_produto
                FOR UPDATE;";

            const string sqlItem = @"
                INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario, subtotal)
                VALUES (@id_venda, @id_produto, @quantidade, @preco_unitario, @subtotal);";

            const string sqlBaixaEstoque = @"
                UPDATE estoque
                SET quantidade_atual = quantidade_atual - @quantidade
                WHERE id_produto = @id_produto;";

            const string sqlMov = @"
                INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo_movimentacao, quantidade, motivo)
                VALUES (@id_produto, @id_usuario, 'SAIDA', @quantidade, @motivo);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlTransaction transacao = conn.BeginTransaction())
                    {
                        try
                        {
                            decimal totalCalculado = 0;
                            foreach (ItemVenda item in venda.Itens)
                            {
                                if (item.Quantidade <= 0)
                                {
                                    throw new Exception("Quantidade inválida para o produto " + item.NomeProduto + ".");
                                }
                                totalCalculado += item.Subtotal;
                            }

                            int idUsuarioFinal = venda.IdUsuario > 0 ? venda.IdUsuario : 1;
                            int novoIdVenda;

                            using (MySqlCommand cmdVenda = new MySqlCommand(sqlVenda, conn, transacao))
                            {
                                cmdVenda.Parameters.AddWithValue("@id_cliente", venda.IdCliente > 0 ? (object)venda.IdCliente : DBNull.Value);
                                cmdVenda.Parameters.AddWithValue("@id_usuario", idUsuarioFinal);
                                cmdVenda.Parameters.AddWithValue("@valor_total", totalCalculado);
                                cmdVenda.Parameters.AddWithValue("@forma_pagamento", venda.FormaPagamento);

                                novoIdVenda = Convert.ToInt32(cmdVenda.ExecuteScalar());
                            }

                            foreach (ItemVenda item in venda.Itens)
                            {
                                int saldoAtual = 0;

                                using (MySqlCommand cmdSaldo = new MySqlCommand(sqlSaldo, conn, transacao))
                                {
                                    cmdSaldo.Parameters.AddWithValue("@id_produto", item.IdProduto);
                                    object res = cmdSaldo.ExecuteScalar();
                                    if (res != null && res != DBNull.Value)
                                    {
                                        saldoAtual = Convert.ToInt32(res);
                                    }
                                }

                                if (item.Quantidade > saldoAtual)
                                {
                                    throw new Exception("Stock insuficiente para '" + item.NomeProduto + "'. Disponível: " + saldoAtual + ".");
                                }

                                using (MySqlCommand cmdItem = new MySqlCommand(sqlItem, conn, transacao))
                                {
                                    cmdItem.Parameters.AddWithValue("@id_venda", novoIdVenda);
                                    cmdItem.Parameters.AddWithValue("@id_produto", item.IdProduto);
                                    cmdItem.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                    cmdItem.Parameters.AddWithValue("@preco_unitario", item.PrecoUnitario);
                                    cmdItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                                    cmdItem.ExecuteNonQuery();
                                }

                                using (MySqlCommand cmdBaixa = new MySqlCommand(sqlBaixaEstoque, conn, transacao))
                                {
                                    cmdBaixa.Parameters.AddWithValue("@id_produto", item.IdProduto);
                                    cmdBaixa.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                    cmdBaixa.ExecuteNonQuery();
                                }

                                using (MySqlCommand cmdMov = new MySqlCommand(sqlMov, conn, transacao))
                                {
                                    cmdMov.Parameters.AddWithValue("@id_produto", item.IdProduto);
                                    cmdMov.Parameters.AddWithValue("@id_usuario", idUsuarioFinal);
                                    cmdMov.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                    cmdMov.Parameters.AddWithValue("@motivo", "Venda #" + novoIdVenda);
                                    cmdMov.ExecuteNonQuery();
                                }
                            }

                            transacao.Commit();
                            return novoIdVenda;
                        }
                        catch
                        {
                            transacao.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao registar venda: " + ex.Message, ex);
            }
        }

        public List<Venda> ListarVendas(DateTime? dataInicio = null, DateTime? dataFim = null, string filtroCliente = "")
        {
            List<Venda> lista = new List<Venda>();
            string sql = @"
                SELECT v.id_venda,
                       v.id_cliente,
                       COALESCE(c.nome, 'Consumidor Final') AS nome_cliente,
                       v.id_usuario,
                       COALESCE(u.nome, 'Sistema') AS nome_usuario,
                       v.data_venda,
                       v.valor_total,
                       v.forma_pagamento,
                       v.status_venda
                FROM vendas v
                LEFT JOIN clientes c ON v.id_cliente = c.id_cliente
                LEFT JOIN usuarios u ON v.id_usuario = u.id_usuario
                WHERE 1 = 1";

            if (dataInicio.HasValue)
            {
                sql += " AND v.data_venda >= @data_inicio";
            }

            if (dataFim.HasValue)
            {
                sql += " AND v.data_venda <= @data_fim";
            }

            if (!string.IsNullOrWhiteSpace(filtroCliente))
            {
                sql += " AND COALESCE(c.nome, 'Consumidor Final') LIKE @filtro_cliente";
            }

            sql += " ORDER BY v.data_venda DESC, v.id_venda DESC;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (dataInicio.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@data_inicio", dataInicio.Value.Date);
                        }

                        if (dataFim.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@data_fim", dataFim.Value.Date.AddDays(1).AddSeconds(-1));
                        }

                        if (!string.IsNullOrWhiteSpace(filtroCliente))
                        {
                            cmd.Parameters.AddWithValue("@filtro_cliente", "%" + filtroCliente.Trim() + "%");
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Venda
                                {
                                    IdVenda = Convert.ToInt32(reader["id_venda"]),
                                    IdCliente = reader["id_cliente"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_cliente"]),
                                    NomeCliente = reader["nome_cliente"].ToString(),
                                    IdUsuario = reader["id_usuario"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_usuario"]),
                                    NomeUsuario = reader["nome_usuario"].ToString(),
                                    DataVenda = Convert.ToDateTime(reader["data_venda"]),
                                    ValorTotal = Convert.ToDecimal(reader["valor_total"]),
                                    FormaPagamento = reader["forma_pagamento"].ToString(),
                                    Status = reader["status_venda"].ToString()
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar vendas: " + ex.Message, ex);
            }
        }

        public List<ItemVenda> ListarItensVenda(int idVenda)
        {
            List<ItemVenda> lista = new List<ItemVenda>();
            const string sql = @"
                SELECT iv.id_item_venda,
                       iv.id_venda,
                       iv.id_produto,
                       p.nome AS nome_produto,
                       iv.quantidade,
                       iv.preco_unitario
                FROM itens_venda iv
                INNER JOIN produtos p ON iv.id_produto = p.id_produto
                WHERE iv.id_venda = @id_venda
                ORDER BY iv.id_item_venda ASC;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_venda", idVenda);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new ItemVenda
                                {
                                    IdItemVenda = Convert.ToInt32(reader["id_item_venda"]),
                                    IdVenda = Convert.ToInt32(reader["id_venda"]),
                                    IdProduto = Convert.ToInt32(reader["id_produto"]),
                                    NomeProduto = reader["nome_produto"].ToString(),
                                    Quantidade = Convert.ToInt32(reader["quantidade"]),
                                    PrecoUnitario = Convert.ToDecimal(reader["preco_unitario"])
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar itens da venda: " + ex.Message, ex);
            }
        }
    }
}