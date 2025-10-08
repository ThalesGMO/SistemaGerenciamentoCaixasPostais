using System.Collections;
using Microsoft.Data.SqlClient;

namespace sistemaGerenciamentoCaixasPostais.Models;

public class CaixaValorHistoricoRepository
{
    public void Inserir(CaixaValorHistorico caixaValorHistorico)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO CaixasValoresHistoricos (IdCaixa, Valor, DataInicioValor, DataFimValor)
                                            VALUES (@IdCaixa, @Valor, @DataInicio, @DataFim)";
        comando.Parameters.AddWithValue("@IdCaixa", caixaValorHistorico.IdCaixa);
        comando.Parameters.AddWithValue("@IdCaixa", caixaValorHistorico.IdCaixa);
        comando.Parameters.AddWithValue("@IdCaixa", caixaValorHistorico.IdCaixa);
        comando.Parameters.AddWithValue("@IdCaixa", caixaValorHistorico.IdCaixa);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(CaixaValorHistorico caixaValorHistorico)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE 
                                    FROM CaixasValoresHistoricos
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@Id", caixaValorHistorico.Id);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(CaixaValorHistorico caixaValorHistorico)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE CaixasValoresHistoricos
                                    SET IdCaixa = @IdCaixa, 
                                        Valor = @Valor, 
                                        DataInicioValor = @DataInicioValor,
                                        DataFimValor = @DataFimValor
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@IdCaixa", caixaValorHistorico.IdCaixa);
        comando.Parameters.AddWithValue("@Valor", caixaValorHistorico.Valor);
        comando.Parameters.AddWithValue("@DataInicioValor", caixaValorHistorico.DataInicioValor);
        comando.Parameters.AddWithValue("@DataFimValor", caixaValorHistorico.DataFimValor);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<CaixaValorHistorico> Buscar()
    {
        var CaixasValoresHistoricos = new List<CaixaValorHistorico>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT  Id,
                                        IdCaixa,
                                        Valor,
                                        DataInicioValor,
                                        DataFimValor,
                                    FROM CaixasValoresHistoricos";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var caixaValorHistorico = new CaixaValorHistorico
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    IdCaixa = reader.GetInt32(reader.GetOrdinal("IdCaixa")),
                    Valor = reader.GetInt32(reader.GetOrdinal("Valor")),
                    DataInicioValor = reader.GetDateTime(reader.GetOrdinal("DataInicioValor")),
                    DataFimValor = reader.GetDateTime(reader.GetOrdinal("DataFimValor")),
                };
                CaixasValoresHistoricos.Add(caixaValorHistorico);
            }
        }
        dbconnection.Close();
        return CaixasValoresHistoricos;
    }
}