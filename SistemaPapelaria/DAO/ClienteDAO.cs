using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ClienteDAO
    {
        private readonly Conexao.Conexao _conexao;

        public ClienteDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public void Inserir(Cliente cliente)
        {
            const string sql = @"
                INSERT INTO clientes (nome, cpf_cnpj, telefone, email, endereco, ativo)
                VALUES (@nome, @cpf_cnpj, @telefone, @email, @endereco, 1);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                        cmd.Parameters.AddWithValue("@cpf_cnpj", string.IsNullOrWhiteSpace(cliente.CpfCnpj) ? (object)DBNull.Value : cliente.CpfCnpj);
                        cmd.Parameters.AddWithValue("@telefone", string.IsNullOrWhiteSpace(cliente.Telefone) ? (object)DBNull.Value : cliente.Telefone);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(cliente.Email) ? (object)DBNull.Value : cliente.Email);
                        cmd.Parameters.AddWithValue("@endereco", string.IsNullOrWhiteSpace(cliente.Endereco) ? (object)DBNull.Value : cliente.Endereco);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar cliente: " + ex.Message, ex);
            }
        }

        public void Atualizar(Cliente cliente)
        {
            const string sql = @"
                UPDATE clientes
                SET nome = @nome,
                    cpf_cnpj = @cpf_cnpj,
                    telefone = @telefone,
                    email = @email,
                    endereco = @endereco
                WHERE id_cliente = @id_cliente;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_cliente", cliente.IdCliente);
                        cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                        cmd.Parameters.AddWithValue("@cpf_cnpj", string.IsNullOrWhiteSpace(cliente.CpfCnpj) ? (object)DBNull.Value : cliente.CpfCnpj);
                        cmd.Parameters.AddWithValue("@telefone", string.IsNullOrWhiteSpace(cliente.Telefone) ? (object)DBNull.Value : cliente.Telefone);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(cliente.Email) ? (object)DBNull.Value : cliente.Email);
                        cmd.Parameters.AddWithValue("@endereco", string.IsNullOrWhiteSpace(cliente.Endereco) ? (object)DBNull.Value : cliente.Endereco);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar cliente: " + ex.Message, ex);
            }
        }

        public void Excluir(int idCliente)
        {
            const string sql = "UPDATE clientes SET ativo = 0 WHERE id_cliente = @id_cliente;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_cliente", idCliente);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao excluir cliente: " + ex.Message, ex);
            }
        }

        public List<Cliente> Listar(string filtro = "")
        {
            List<Cliente> lista = new List<Cliente>();
            string sql = @"
                SELECT id_cliente, nome, cpf_cnpj, telefone, email, endereco, ativo
                FROM clientes
                WHERE ativo = 1";

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " AND (nome LIKE @filtro OR cpf_cnpj LIKE @filtro)";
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
                                lista.Add(new Cliente
                                {
                                    IdCliente = Convert.ToInt32(reader["id_cliente"]),
                                    Nome = reader["nome"].ToString(),
                                    CpfCnpj = reader["cpf_cnpj"] == DBNull.Value ? string.Empty : reader["cpf_cnpj"].ToString(),
                                    Telefone = reader["telefone"] == DBNull.Value ? string.Empty : reader["telefone"].ToString(),
                                    Email = reader["email"] == DBNull.Value ? string.Empty : reader["email"].ToString(),
                                    Endereco = reader["endereco"] == DBNull.Value ? string.Empty : reader["endereco"].ToString(),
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
                throw new Exception("Erro ao listar clientes: " + ex.Message, ex);
            }
        }
    }
}