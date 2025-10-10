using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.Models;

namespace sistemaGerenciamentoCaixasPostais.Repository;

public class ClienteRepository
{
    public void Inserir(Cliente cliente)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO Clientes (Nome, RazaoSocial, Cpf_Cnpj, Telefone, Email)
                                    VALUES (@Nome, @RazaoSocial, @Cpf_Cnpj, @Telefone, @Email)";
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

    public static IEnumerable<Cliente> Buscar()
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
                                        FROM Clientes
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

    public IEnumerable<Cliente> BuscarNome(string nomeCliente)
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
                                        WHERE Nome LIKE '%'+ @Nome + '%'";
        comando.Parameters.AddWithValue("@Nome", nomeCliente);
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

    public bool CpfJaExiste(string cpfCnpj)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT CASE 
						            WHEN EXISTS (SELECT 1 
											FROM Clientes AS c
											WHERE c.Cpf_Cnpj = @cpfCnpj)	
						            THEN 1 
						            ELSE 0
						            END as CpfExiste;";
        comando.Parameters.AddWithValue("@cpfCnpj", cpfCnpj);
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            int cpfExist = 0;
            if (reader.Read())
                cpfExist = reader.GetInt32(reader.GetOrdinal("CpfExiste"));
            return cpfExist == 1;
        }
    }
}
