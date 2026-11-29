using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class EstoqueDAO
    {
        private readonly Conexao.Conexao _conexao;

        public EstoqueDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public List<Produto> ListarPosicaoEstoque(string filtro = "", bool apenasEstoqueBaixo = false)
        {
            List<Produto> lista = new List<Produto>();
            string sql = @"
                SELECT p.id_produto,
                       p.codigo_barras,
                       p.nome,
                       p.descricao,
                       p.preco_venda,
                       p.estoque_minimo,
                       p.id_categoria,
                       c.nome AS nome_categoria,
                       COALESCE(e.quantidade_atual, 0) AS quantidade_atual,
                       p.ativo
                FROM produtos p
                INNER JOIN categorias c ON p.id_categoria = c.id_categoria
                LEFT JOIN estoque e ON p.id_produto = e.id_produto
                WHERE p.ativo = 1";

            if (apenasEstoqueBaixo)
            {
                sql += " AND COALESCE(e.quantidade_atual, 0) <= p.estoque_minimo";
            }

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " AND (p.nome LIKE @filtro OR p.codigo_barras LIKE @filtro OR c.nome LIKE @filtro)";
            }

            sql += " ORDER BY p.nome ASC;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(filtro))
                        {
                            cmd.Parameters.AddWithValue("@filtro", "%" + filtro.Trim() + "%");
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Produto
                                {
                                    IdProduto = Convert.ToInt32(reader["id_produto"]),
                                    CodigoBarras = reader["codigo_barras"] == DBNull.Value ? string.Empty : reader["codigo_barras"].ToString(),
                                    Nome = reader["nome"].ToString(),
                                    Descricao = reader["descricao"] == DBNull.Value ? string.Empty : reader["descricao"].ToString(),
                                    PrecoVenda = Convert.ToDecimal(reader["preco_venda"]),
                                    EstoqueMinimo = Convert.ToInt32(reader["estoque_minimo"]),
                                    IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                                    NomeCategoria = reader["nome_categoria"].ToString(),
                                    QuantidadeAtual = Convert.ToInt32(reader["quantidade_atual"]),
                                    Ativo = Convert.ToBoolean(reader["ativo"])
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao consultar posição de estoque: " + ex.Message, ex);
            }
        }

        public List<MovimentacaoEstoque> ListarMovimentacoes(int idProduto = 0)
        {
            List<MovimentacaoEstoque> lista = new List<MovimentacaoEstoque>();
            string sql = @"
                SELECT m.id_movimentacao,
                       m.id_produto,
                       p.nome AS nome_produto,
                       m.id_usuario,
                       COALESCE(u.nome, 'Sistema') AS nome_usuario,
                       m.tipo_movimentacao,
                       m.quantidade,
                       m.motivo,
                       m.data_movimentacao
                FROM movimentacoes_estoque m
                INNER JOIN produtos p ON m.id_produto = p.id_produto
                LEFT JOIN usuarios u ON m.id_usuario = u.id_usuario";

            if (idProduto > 0)
            {
                sql += " WHERE m.id_produto = @id_produto";
            }

            sql += " ORDER BY m.data_movimentacao DESC, m.id_movimentacao DESC LIMIT 100;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (idProduto > 0)
                        {
                            cmd.Parameters.AddWithValue("@id_produto", idProduto);
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new MovimentacaoEstoque
                                {
                                    IdMovimentacao = Convert.ToInt32(reader["id_movimentacao"]),
                                    IdProduto = Convert.ToInt32(reader["id_produto"]),
                                    NomeProduto = reader["nome_produto"].ToString(),
                                    IdUsuario = reader["id_usuario"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_usuario"]),
                                    NomeUsuario = reader["nome_usuario"].ToString(),
                                    Tipo = reader["tipo_movimentacao"].ToString(),
                                    Quantidade = Convert.ToInt32(reader["quantidade"]),
                                    Motivo = reader["motivo"] == DBNull.Value ? string.Empty : reader["motivo"].ToString(),
                                    DataMovimentacao = Convert.ToDateTime(reader["data_movimentacao"])
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar movimentações de estoque: " + ex.Message, ex);
            }
        }

        public void RegistrarMovimentacao(MovimentacaoEstoque mov)
        {
            if (mov.Quantidade <= 0)
            {
                throw new Exception("A quantidade deve ser maior que zero.");
            }

            const string sqlSaldo = @"
                SELECT COALESCE(quantidade_atual, 0)
                FROM estoque
                WHERE id_produto = @id_produto
                FOR UPDATE;";

            const string sqlAtualizaEstoque = @"
                INSERT INTO estoque (id_produto, quantidade_atual)
                VALUES (@id_produto, @quantidade_atual)
                ON DUPLICATE KEY UPDATE quantidade_atual = @quantidade_atual;";

            const string sqlInsereMov = @"
                INSERT INTO movimentacoes_estoque (id_produto, id_usuario, tipo_movimentacao, quantidade, motivo)
                VALUES (@id_produto, @id_usuario, @tipo_movimentacao, @quantidade, @motivo);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlTransaction transacao = conn.BeginTransaction())
                    {
                        try
                        {
                            int saldoAtual = 0;

                            using (MySqlCommand cmdSaldo = new MySqlCommand(sqlSaldo, conn, transacao))
                            {
                                cmdSaldo.Parameters.AddWithValue("@id_produto", mov.IdProduto);
                                object resultado = cmdSaldo.ExecuteScalar();
                                if (resultado != null && resultado != DBNull.Value)
                                {
                                    saldoAtual = Convert.ToInt32(resultado);
                                }
                            }

                            int novoSaldo;
                            string tipoUpper = mov.Tipo.ToUpper();

                            if (tipoUpper == "ENTRADA")
                            {
                                novoSaldo = saldoAtual + mov.Quantidade;
                            }
                            else if (tipoUpper == "SAIDA")
                            {
                                if (mov.Quantidade > saldoAtual)
                                {
                                    throw new Exception("Estoque insuficiente. Saldo atual: " + saldoAtual + ".");
                                }
                                novoSaldo = saldoAtual - mov.Quantidade;
                            }
                            else if (tipoUpper == "AJUSTE")
                            {
                                novoSaldo = mov.Quantidade;
                            }
                            else
                            {
                                throw new Exception("Tipo de movimentação inválido.");
                            }

                            using (MySqlCommand cmdEst = new MySqlCommand(sqlAtualizaEstoque, conn, transacao))
                            {
                                cmdEst.Parameters.AddWithValue("@id_produto", mov.IdProduto);
                                cmdEst.Parameters.AddWithValue("@quantidade_atual", novoSaldo);
                                cmdEst.ExecuteNonQuery();
                            }

                            int idUsuarioFinal = mov.IdUsuario > 0 ? mov.IdUsuario : 1;

                            using (MySqlCommand cmdMov = new MySqlCommand(sqlInsereMov, conn, transacao))
                            {
                                cmdMov.Parameters.AddWithValue("@id_produto", mov.IdProduto);
                                cmdMov.Parameters.AddWithValue("@id_usuario", idUsuarioFinal);
                                cmdMov.Parameters.AddWithValue("@tipo_movimentacao", tipoUpper);
                                cmdMov.Parameters.AddWithValue("@quantidade", mov.Quantidade);
                                cmdMov.Parameters.AddWithValue("@motivo", string.IsNullOrWhiteSpace(mov.Motivo) ? (object)DBNull.Value : mov.Motivo);
                                cmdMov.ExecuteNonQuery();
                            }

                            transacao.Commit();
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
                throw new Exception("Erro ao registrar movimentação de estoque: " + ex.Message, ex);
            }
        }
    }
}