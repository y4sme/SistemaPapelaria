using System;
using MySql.Data.MySqlClient;

namespace SistemaPapelaria.DAO
{
    public class PromocaoDAO
    {
        private readonly SistemaPapelaria.Conexao.Conexao _conexao;

        public PromocaoDAO()
        {
            _conexao = new SistemaPapelaria.Conexao.Conexao();
        }

        public decimal ObterPercentualDescontoAtivo(int idProduto)
        {
            const string sql = @"
                SELECT COALESCE(MAX(pr.percentual_desconto), 0)
                FROM promocao_produto pp
                INNER JOIN promocoes pr ON pr.id_promocao = pp.id_promocao
                WHERE pp.id_produto = @idProduto
                  AND pr.ativa = 1
                  AND CURDATE() BETWEEN pr.data_inicio AND pr.data_fim;";

            try
            {
                using (MySqlConnection conn = _conexao.ObterConexao())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProduto", idProduto);
                        object resultado = cmd.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            return Convert.ToDecimal(resultado);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao consultar promoção do produto: " + ex.Message, ex);
            }

            return 0m;
        }
    }
}