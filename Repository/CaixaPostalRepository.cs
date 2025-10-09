namespace sistemaGerenciamentoCaixasPostais.Repository;

using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.Models;

public class CaixaPostalRepository
{
    public void Inserir(CaixaPostal caixaPostal)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO CaixasPostais (IdStatus, Identificador)
                                    VALUES (@IdStatus, @Identificador)";
        comando.Parameters.AddWithValue("@IdStatus", caixaPostal.IdStatus);
        comando.Parameters.AddWithValue("@Identificador", caixaPostal.Identificador);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(CaixaPostal caixaPostal)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE FROM CaixasPostais
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@Id", caixaPostal.Id);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(CaixaPostal caixaPostal)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE CaixasPostais 
                                        SET IdStatus = @IdStatus,
                                            Identificador = @Identificador
                                        WHERE Id = @Id";

        comando.Parameters.AddWithValue("@Id", caixaPostal.Id);
        comando.Parameters.AddWithValue("@IdStatus", caixaPostal.IdStatus);
        comando.Parameters.AddWithValue("@Identificador", caixaPostal.Identificador);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<CaixaPostal> Buscar()
    {
        var caixaspostais = new List<CaixaPostal>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT 
                                    Id, 
                                    IdStatus,
                                    Identificador
                                        FROM CaixasPostais";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var caixaPostal = new CaixaPostal
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    IdStatus = reader.GetInt32(reader.GetOrdinal("IdStatus")),
                    Identificador = reader.GetString(reader.GetOrdinal("Identificador"))
                };
                caixaspostais.Add(caixaPostal);
            }
        }
        dbconnection.Close();
        return caixaspostais;
    }
}