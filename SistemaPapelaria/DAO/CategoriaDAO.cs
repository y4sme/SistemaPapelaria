using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class CategoriaDAO
    {
        private readonly Conexao.Conexao _conexao;

        public CategoriaDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public void Inserir(Categoria categoria)
        {
            const string sql = @"
                INSERT INTO categorias (nome, descricao)
                VALUES (@nome, @descricao);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", categoria.Nome);
                        cmd.Parameters.AddWithValue("@descricao", string.IsNullOrWhiteSpace(categoria.Descricao) ? (object)DBNull.Value : categoria.Descricao);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar categoria: " + ex.Message, ex);
            }
        }

        public void Atualizar(Categoria categoria)
        {
            const string sql = @"
                UPDATE categorias
                SET nome = @nome,
                    descricao = @descricao
                WHERE id_categoria = @id_categoria;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_categoria", categoria.IdCategoria);
                        cmd.Parameters.AddWithValue("@nome", categoria.Nome);
                        cmd.Parameters.AddWithValue("@descricao", string.IsNullOrWhiteSpace(categoria.Descricao) ? (object)DBNull.Value : categoria.Descricao);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar categoria: " + ex.Message, ex);
            }
        }

        public void Excluir(int idCategoria)
        {
            const string sql = "DELETE FROM categorias WHERE id_categoria = @id_categoria;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_categoria", idCategoria);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1451)
                {
                    throw new Exception("Não é possível excluir esta categoria porque existem produtos vinculados a ela.", ex);
                }

                throw new Exception("Erro ao excluir categoria: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao excluir categoria: " + ex.Message, ex);
            }
        }

        public List<Categoria> Listar(string filtro = "")
        {
            List<Categoria> lista = new List<Categoria>();
            string sql = @"
                SELECT id_categoria, nome, descricao
                FROM categorias";

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " WHERE nome LIKE @filtro OR descricao LIKE @filtro";
            }

            sql += " ORDER BY nome ASC;";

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
                                lista.Add(new Categoria
                                {
                                    IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                                    Nome = reader["nome"].ToString(),
                                    Descricao = reader["descricao"] == DBNull.Value ? string.Empty : reader["descricao"].ToString()
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar categorias: " + ex.Message, ex);
            }
        }
    }
}