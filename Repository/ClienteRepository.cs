using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.models;

namespace sistemaGerenciamentoCaixasPostais.repository;

public class ClienteRepository
{
    public void Inserir(Cliente cliente)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO Clientes (Id, Nome, RazaoSocial, Cpf_Cnpj, Telefone, Email)
                                    VALUES (@Id ,@Nome, @RazaoSocial, @Cpf_Cnpj, @Telefone, @Email)";
        comando.Parameters.AddWithValue("@Id", cliente.Id);
        comando.Parameters.AddWithValue("@Nome", cliente.Nome);
        comando.Parameters.AddWithValue("@RazaoSocial", cliente.RazaoSocial);
        comando.Parameters.AddWithValue("@Cpf_Cnpj", cliente.CpfCnpj);
        comando.Parameters.AddWithValue("@Telefone", cliente.Telefone);
        comando.Parameters.AddWithValue("@Email", cliente.Email);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(Cliente cliente)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE FROM Clientes 
                                    WHERE Id = @Id
                                ";
        comando.Parameters.AddWithValue("@Id", cliente.Id);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(Cliente cliente)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE Clientes
                                    SET Nome = @Nome,
                                        RazaoSocial = @RazaoSocial,
                                        Cpf_Cnpj = @Cpj_Cnpj,
                                        Telefone = @Telefone,
                                        Email = @Email
                                    WHERE Id = @Id;
                                ";
        comando.Parameters.AddWithValue("@Id", cliente.Id);
        comando.Parameters.AddWithValue("@Nome", cliente.Nome);
        comando.Parameters.AddWithValue("@RazaoSocial", cliente.RazaoSocial);
        comando.Parameters.AddWithValue("@Cpf_Cnpj", cliente.CpfCnpj);
        comando.Parameters.AddWithValue("@Telefone", cliente.Telefone);
        comando.Parameters.AddWithValue("@Email", cliente.Email);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<Cliente> Buscar()
    {
        var clientes = new List<Cliente>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT
                                    Id,
                                    Nome,
                                    RazaoSocial,
                                    Cpf_Cnpj,
                                    Telefone,
                                    Email
                                        FROM Pagamentos
                                ";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var cliente = new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader.GetString(reader.GetOrdinal("Nome")),
                    RazaoSocial = reader.GetString(reader.GetOrdinal("RazaoSocial")),
                    CpfCnpj = reader.GetString(reader.GetOrdinal("Cpf_Cnpj")),
                    Telefone = reader.GetString(reader.GetOrdinal("Telefone")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                clientes.Add(cliente);
            }
        }
        dbconnection.Close();
        return clientes;
    }

    public IEnumerable<Cliente> BuscarNome()
    {
        var clientes = new List<Cliente>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT
                                    Id,
                                    Nome,
                                    RazaoSocial,
                                    Cpf_Cnpj,
                                    Telefone,
                                    Email
                                        FROM Pagamentos
                                        WHERE Nome = @Nome;
                                ";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var cliente = new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader.GetString(reader.GetOrdinal("Nome")),
                    RazaoSocial = reader.GetString(reader.GetOrdinal("RazaoSocial")),
                    CpfCnpj = reader.GetString(reader.GetOrdinal("Cpf_Cnpj")),
                    Telefone = reader.GetString(reader.GetOrdinal("Telefone")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                clientes.Add(cliente);
            }
        }
        dbconnection.Close();
        return clientes;
    }
}
