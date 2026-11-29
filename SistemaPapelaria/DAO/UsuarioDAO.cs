using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Conexao;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class UsuarioDAO
    {
        private readonly Conexao.Conexao _conexao;

        public UsuarioDAO()
        {
            _conexao = new Conexao.Conexao();
        }

        public Usuario Autenticar(string login, string senha)
        {
            const string sql = @"
                SELECT id_usuario, nome, login, senha, perfil, ativo, criado_em
                FROM usuarios
                WHERE login = @login AND senha = @senha AND ativo = 1
                LIMIT 1;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@senha", senha);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Usuario
                                {
                                    IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                                    Nome = reader["nome"].ToString(),
                                    Login = reader["login"].ToString(),
                                    Senha = reader["senha"].ToString(),
                                    Perfil = reader["perfil"].ToString(),
                                    Ativo = Convert.ToBoolean(reader["ativo"]),
                                    CriadoEm = Convert.ToDateTime(reader["criado_em"])
                                };
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao autenticar usuário: " + ex.Message, ex);
            }
        }

        public List<Usuario> Listar(string filtro = "")
        {
            List<Usuario> lista = new List<Usuario>();
            string sql = @"
                SELECT id_usuario, nome, login, senha, perfil, ativo, criado_em
                FROM usuarios
                WHERE ativo = 1";

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                sql += " AND (nome LIKE @filtro OR login LIKE @filtro OR perfil LIKE @filtro)";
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
                                lista.Add(new Usuario
                                {
                                    IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                                    Nome = reader["nome"].ToString(),
                                    Login = reader["login"].ToString(),
                                    Senha = reader["senha"].ToString(),
                                    Perfil = reader["perfil"].ToString(),
                                    Ativo = Convert.ToBoolean(reader["ativo"]),
                                    CriadoEm = Convert.ToDateTime(reader["criado_em"])
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar usuários: " + ex.Message, ex);
            }
        }

        public void Inserir(Usuario usuario)
        {
            const string sql = @"
                INSERT INTO usuarios (nome, login, senha, perfil, ativo)
                VALUES (@nome, @login, @senha, @perfil, 1);";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                        cmd.Parameters.AddWithValue("@login", usuario.Login);
                        cmd.Parameters.AddWithValue("@senha", usuario.Senha);
                        cmd.Parameters.AddWithValue("@perfil", usuario.Perfil);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    throw new Exception("Já existe um usuário cadastrado com esse login.", ex);
                }

                throw new Exception("Erro ao cadastrar usuário: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar usuário: " + ex.Message, ex);
            }
        }

        public void Atualizar(Usuario usuario)
        {
            const string sql = @"
                UPDATE usuarios
                SET nome = @nome,
                    login = @login,
                    senha = @senha,
                    perfil = @perfil
                WHERE id_usuario = @id_usuario;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_usuario", usuario.IdUsuario);
                        cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                        cmd.Parameters.AddWithValue("@login", usuario.Login);
                        cmd.Parameters.AddWithValue("@senha", usuario.Senha);
                        cmd.Parameters.AddWithValue("@perfil", usuario.Perfil);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    throw new Exception("Já existe um usuário cadastrado com esse login.", ex);
                }

                throw new Exception("Erro ao atualizar usuário: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar usuário: " + ex.Message, ex);
            }
        }

        public void Excluir(int idUsuario)
        {
            const string sql = "UPDATE usuarios SET ativo = 0 WHERE id_usuario = @id_usuario;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao excluir usuário: " + ex.Message, ex);
            }
        }
    }
}