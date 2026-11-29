using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ProdutoDAO
    {
        private readonly Conexao.Conexao _conexao;

        public ProdutoDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public void Inserir(Produto produto, int estoqueInicial)
        {
            const string sqlProduto = @"
                INSERT INTO produtos (codigo_barras, nome, descricao, preco_venda, estoque_minimo, id_categoria, ativo)
                VALUES (@codigo_barras, @nome, @descricao, @preco_venda, @estoque_minimo, @id_categoria, 1);
                SELECT LAST_INSERT_ID();";

            const string sqlEstoque = @"
                INSERT INTO estoque (id_produto, quantidade_atual)
                VALUES (@id_produto, @quantidade_atual);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlTransaction transacao = conn.BeginTransaction())
                    {
                        try
                        {
                            int novoIdProduto;

                            using (MySqlCommand cmdProd = new MySqlCommand(sqlProduto, conn, transacao))
                            {
                                cmdProd.Parameters.AddWithValue("@codigo_barras", string.IsNullOrWhiteSpace(produto.CodigoBarras) ? (object)DBNull.Value : produto.CodigoBarras);
                                cmdProd.Parameters.AddWithValue("@nome", produto.Nome);
                                cmdProd.Parameters.AddWithValue("@descricao", string.IsNullOrWhiteSpace(produto.Descricao) ? (object)DBNull.Value : produto.Descricao);
                                cmdProd.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
                                cmdProd.Parameters.AddWithValue("@estoque_minimo", produto.EstoqueMinimo);
                                cmdProd.Parameters.AddWithValue("@id_categoria", produto.IdCategoria);

                                novoIdProduto = Convert.ToInt32(cmdProd.ExecuteScalar());
                            }

                            using (MySqlCommand cmdEst = new MySqlCommand(sqlEstoque, conn, transacao))
                            {
                                cmdEst.Parameters.AddWithValue("@id_produto", novoIdProduto);
                                cmdEst.Parameters.AddWithValue("@quantidade_atual", estoqueInicial);
                                cmdEst.ExecuteNonQuery();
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
                throw new Exception("Erro ao cadastrar produto: " + ex.Message, ex);
            }
        }

        public void Atualizar(Produto produto)
        {
            const string sql = @"
                UPDATE produtos
                SET codigo_barras = @codigo_barras,
                    nome = @nome,
                    descricao = @descricao,
                    preco_venda = @preco_venda,
                    estoque_minimo = @estoque_minimo,
                    id_categoria = @id_categoria
                WHERE id_produto = @id_produto;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_produto", produto.IdProduto);
                        cmd.Parameters.AddWithValue("@codigo_barras", string.IsNullOrWhiteSpace(produto.CodigoBarras) ? (object)DBNull.Value : produto.CodigoBarras);
                        cmd.Parameters.AddWithValue("@nome", produto.Nome);
                        cmd.Parameters.AddWithValue("@descricao", string.IsNullOrWhiteSpace(produto.Descricao) ? (object)DBNull.Value : produto.Descricao);
                        cmd.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
                        cmd.Parameters.AddWithValue("@estoque_minimo", produto.EstoqueMinimo);
                        cmd.Parameters.AddWithValue("@id_categoria", produto.IdCategoria);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar produto: " + ex.Message, ex);
            }
        }

        public void Excluir(int idProduto)
        {
            const string sql = "UPDATE produtos SET ativo = 0 WHERE id_produto = @id_produto;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_produto", idProduto);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao excluir produto: " + ex.Message, ex);
            }
        }

        public List<Produto> Listar(string filtro = "", int idCategoriaFiltro = 0)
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

            if (idCategoriaFiltro > 0)
            {
                sql += " AND p.id_categoria = @id_categoria";
            }

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " AND (p.nome LIKE @filtro OR p.codigo_barras LIKE @filtro OR p.descricao LIKE @filtro)";
            }

            sql += " ORDER BY p.nome ASC;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (idCategoriaFiltro > 0)
                        {
                            cmd.Parameters.AddWithValue("@id_categoria", idCategoriaFiltro);
                        }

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
                throw new Exception("Erro ao listar produtos: " + ex.Message, ex);
            }
        }
    }
}