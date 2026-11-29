using System;
using MySql.Data.MySqlClient;

namespace SistemaPapelaria.Conexao
{
    public class Conexao
    {
        private readonly string _connectionString;

        public Conexao()
        {
            _connectionString = "Server=localhost;Port=3306;Database=papelaria_db;Uid=root;Pwd=root;CharSet=utf8mb4;";
        }

        public MySqlConnection ObterConexao()
        {
            return new MySqlConnection(_connectionString);
        }

        public bool TestarConexao(out string mensagemErro)
        {
            mensagemErro = string.Empty;
            try
            {
                using (MySqlConnection conn = ObterConexao())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensagemErro = ex.Message;
                return false;
            }
        }
    }
}