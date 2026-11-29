using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class FornecedorDAO
    {
        private readonly Conexao.Conexao _conexao;

        public FornecedorDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public void Inserir(Fornecedor fornecedor)
        {
            const string sql = @"
                INSERT INTO fornecedores (razao_social, cnpj, telefone, email, ativo)
                VALUES (@razao_social, @cnpj, @telefone, @email, 1);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@razao_social", fornecedor.RazaoSocial);
                        cmd.Parameters.AddWithValue("@cnpj", fornecedor.Cnpj);
                        cmd.Parameters.AddWithValue("@telefone", string.IsNullOrWhiteSpace(fornecedor.Telefone) ? (object)DBNull.Value : fornecedor.Telefone);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(fornecedor.Email) ? (object)DBNull.Value : fornecedor.Email);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar fornecedor: " + ex.Message, ex);
            }
        }

        public void Atualizar(Fornecedor fornecedor)
        {
            const string sql = @"
                UPDATE fornecedores
                SET razao_social = @razao_social,
                    cnpj = @cnpj,
                    telefone = @telefone,
                    email = @email
                WHERE id_fornecedor = @id_fornecedor;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_fornecedor", fornecedor.IdFornecedor);
                        cmd.Parameters.AddWithValue("@razao_social", fornecedor.RazaoSocial);
                        cmd.Parameters.AddWithValue("@cnpj", fornecedor.Cnpj);
                        cmd.Parameters.AddWithValue("@telefone", string.IsNullOrWhiteSpace(fornecedor.Telefone) ? (object)DBNull.Value : fornecedor.Telefone);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(fornecedor.Email) ? (object)DBNull.Value : fornecedor.Email);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar fornecedor: " + ex.Message, ex);
            }
        }

        public void Excluir(int idFornecedor)
        {
            const string sql = "UPDATE fornecedores SET ativo = 0 WHERE id_fornecedor = @id_fornecedor;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_fornecedor", idFornecedor);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao excluir fornecedor: " + ex.Message, ex);
            }
        }

        public List<Fornecedor> Listar(string filtro = "")
        {
            List<Fornecedor> lista = new List<Fornecedor>();
            string sql = @"
                SELECT id_fornecedor, razao_social, cnpj, telefone, email, ativo
                FROM fornecedores
                WHERE ativo = 1";

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " AND (razao_social LIKE @filtro OR cnpj LIKE @filtro)";
            }

            sql += " ORDER BY razao_social ASC;";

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
                                lista.Add(new Fornecedor
                                {
                                    IdFornecedor = Convert.ToInt32(reader["id_fornecedor"]),
                                    RazaoSocial = reader["razao_social"].ToString(),
                                    Cnpj = reader["cnpj"].ToString(),
                                    Telefone = reader["telefone"] == DBNull.Value ? string.Empty : reader["telefone"].ToString(),
                                    Email = reader["email"] == DBNull.Value ? string.Empty : reader["email"].ToString(),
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
                throw new Exception("Erro ao listar fornecedores: " + ex.Message, ex);
            }
        }

        // Métodos auxiliares para relacionamento N:N (fornecedor_produto)
        public void VincularProduto(int idFornecedor, int idProduto, decimal precoCustoReferencia)
        {
            const string sql = @"
                INSERT INTO fornecedor_produto (id_fornecedor, id_produto, preco_custo_referencia)
                VALUES (@id_fornecedor, @id_produto, @preco_custo_referencia)
                ON DUPLICATE KEY UPDATE preco_custo_referencia = VALUES(preco_custo_referencia);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_fornecedor", idFornecedor);
                        cmd.Parameters.AddWithValue("@id_produto", idProduto);
                        cmd.Parameters.AddWithValue("@preco_custo_referencia", precoCustoReferencia);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao vincular produto ao fornecedor: " + ex.Message, ex);
            }
        }

        public void DesvincularProduto(int idFornecedor, int idProduto)
        {
            const string sql = @"
                DELETE FROM fornecedor_produto
                WHERE id_fornecedor = @id_fornecedor AND id_produto = @id_produto;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_fornecedor", idFornecedor);
                        cmd.Parameters.AddWithValue("@id_produto", idProduto);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao desvincular produto do fornecedor: " + ex.Message, ex);
            }
        }
    }
}