namespace sistemaGerenciamentoCaixasPostais.Repository;

using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.Models;

public class ResponsavelRepository
{
    public void Inserir(Responsavel responsavel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO Responsaveis (Nome, Telefone, Email)
                                    VALUES (@Nome, @Telefone, @Email)";
        comando.Parameters.AddWithValue("@Nome", responsavel.Nome);
        comando.Parameters.AddWithValue("@Telefone", responsavel.Telefone);
        comando.Parameters.AddWithValue("@Email", responsavel.Email);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(Responsavel responsavel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE FROM Responsaveis
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@Id", responsavel.Id);      
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(Responsavel responsavel)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE Responsaveis
                                    SET Nome = @Nome
                                        Telefone = @Telefone
                                        Email = @Email";
        comando.Parameters.AddWithValue("@Nome", responsavel.Nome);
        comando.Parameters.AddWithValue("@Telefone", responsavel.Telefone);
        comando.Parameters.AddWithValue("@Email", responsavel.Email);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<Responsavel> Buscar()
    {
        var responsaveis = new List<Responsavel>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT 
                                Id,
                                Nome, 
                                Telefone, 
                                Email, 
                                FROM Responsaveis";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var responsavel = new Responsavel()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader.GetString(reader.GetOrdinal("Nome")),
                    Telefone = reader.GetString(reader.GetOrdinal("Telefone")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                responsaveis.Add(responsavel);
            }
        }
        dbconnection.Close();
        return responsaveis;
    }

    public IEnumerable<Responsavel> BuscarNome()
    {
        var responsaveis = new List<Responsavel>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT 
                                Id,
                                Nome, 
                                Telefone, 
                                Email, 
                                FROM Responsaveis
                                WHERE Nome LIKE '%'+ @Nome + '%'";

        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var responsavel = new Responsavel()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader.GetString(reader.GetOrdinal("Nome")),
                    Telefone = reader.GetString(reader.GetOrdinal("Telefone")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                responsaveis.Add(responsavel);
            }
        }
        dbconnection.Close();
        return responsaveis;
    }
}

