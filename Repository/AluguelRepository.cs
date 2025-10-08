using System.Xml.Serialization;
using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.models;

namespace sistemaGerenciamentoCaixasPostais.repository;

public class AluguelRepository
{
    public void Inserir(Aluguel aluguel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO Alugueis  (IdCaixa, IdCliente, IdResponsavel, IdStatus, DataInicio, DataFim)
                                        VALUES (@IdCaixa, @IdCliente, @IdResponsavel, @IdStatus, @DataInicio, @DataFim)";
        comando.Parameters.AddWithValue("@IdCaixa", aluguel.IdCaixa);
        comando.Parameters.AddWithValue("@IdCliente", aluguel.IdCliente);
        comando.Parameters.AddWithValue("@IdResponsavel", aluguel.IdResponsavel);
        comando.Parameters.AddWithValue("@IdStatus", aluguel.IdStatus);
        comando.Parameters.AddWithValue("@DataInicio", aluguel.DataInicio);
        comando.Parameters.AddWithValue("@DataFim", aluguel.DataFim);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(Aluguel aluguel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE FROM Alugueis
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@Id", aluguel.Id);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(Aluguel aluguel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE Alugueis 
                                        SET IdCaixa = @IdCaixa,
                                            IdCliente = @IdCliente,
                                            IdResponsavel = @IdResponsavel, 
                                            IdStatus = @IdStatus,
                                            DataInicio = @DataInicio,
                                            DataFim = @DataFim
                                        WHERE Id = @Id";
        comando.Parameters.AddWithValue("@IdCaixa", aluguel.Id);
        comando.Parameters.AddWithValue("@IdCliente", aluguel.IdCliente);
        comando.Parameters.AddWithValue("@IdResponsavel", aluguel.IdResponsavel);
        comando.Parameters.AddWithValue("@IdStatus", aluguel.IdStatus);
        comando.Parameters.AddWithValue("@DataInicio", aluguel.DataInicio);
        comando.Parameters.AddWithValue("@DataFim", aluguel.DataFim);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<Aluguel> Buscar()
    {
        var alugueis = new List<Aluguel>();
        var caixaspostais = new List<CaixaPostal>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT Id
                                        IdCaixa
                                        IdCliente
                                        IdResponsavel
                                        IdStatus,
                                        DataInicio,
                                        DataFim
                                    FROM Alugueis";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var aluguel = new Aluguel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    IdCaixa = reader.GetInt32(reader.GetOrdinal("IdCaixa")),
                    IdCliente = reader.GetInt32(reader.GetOrdinal("IdCliente")),
                    IdResponsavel = reader.GetInt32(reader.GetOrdinal("IdResponsavel")),
                    IdStatus = reader.GetInt32(reader.GetOrdinal("IdStatus")),
                    DataInicio = reader.GetDateTime(reader.GetOrdinal("DataInicio")),
                    DataFim = reader.GetDateTime(reader.GetOrdinal("DataFim")),
                };
                alugueis.Add(aluguel);
            }
        }
        dbconnection.Close();
        return alugueis;
    }
}