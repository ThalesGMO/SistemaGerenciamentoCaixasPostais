namespace sistemaGerenciamentoCaixasPostais.repository;

using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.models;

public class PagamentoRepository
{
    public void Inserir(Pagamento pagamento)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"INSERT INTO Pagamentos (IdAluguel, IdStatus, IdFormaPagamento, Valor, DataLancamento, DataVencimento) 
                                    VALUES (@IdAluguel, @IdStatus, @IdFormaPagamento, @Valor, @DataLancamento, @DataVencimento)
                                ";
        comando.Parameters.AddWithValue("@IdAluguel", pagamento.IdAluguel);
        comando.Parameters.AddWithValue("@IdStatus", pagamento.IdStatus);
        comando.Parameters.AddWithValue("@IdFormaPagamento", pagamento.IdFormaPagamento);
        comando.Parameters.AddWithValue("@Valor", pagamento.Valor);
        comando.Parameters.AddWithValue("@DataLancamento", pagamento.DataLancamento);
        comando.Parameters.AddWithValue("@DataVencimento", pagamento.DataVencimento);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Deletar(Pagamento pagamento)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"DELETE FROM Pagamentos
                                    WHERE Id = @Id";
        comando.Parameters.AddWithValue("@Id", pagamento.Id);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public void Atualizar(Pagamento pagamento)
    {
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"UPDATE Pagamentos 
                                        SET IdAluguel = @IdAluguel, 
                                        IdStatus = @IdStatus, 
                                        IdFormaPagamento = @IdFormaPagamento, 
                                        Valor = @Valor, 
                                        DataLancamento = @DataLancamento, 
                                        DataVencimento = @DataVencimento,
                                WHERE Id = @Id;
                                ";
        comando.Parameters.AddWithValue("@IdAluguel", pagamento.IdAluguel);
        comando.Parameters.AddWithValue("@IdStatus", pagamento.IdStatus);
        comando.Parameters.AddWithValue("@IdFormaPagamento", pagamento.IdFormaPagamento);
        comando.Parameters.AddWithValue("@Valor", pagamento.Valor);
        comando.Parameters.AddWithValue("@DataLancamento", pagamento.DataLancamento);
        comando.Parameters.AddWithValue("@DataVencimento", pagamento.DataVencimento);
        comando.ExecuteNonQuery();
        dbconnection.Close();
    }

    public IEnumerable<Pagamento> Buscar()
    {

        var pagamentos = new List<Pagamento>();
        var dbconnection = Dbconnection.Getconnection();
        var comando = dbconnection.CreateCommand();
        comando.CommandText = @"SELECT 
                                Id,
                                IdAluguel, 
                                IdStatus, 
                                IdFormaPagamento, 
                                Valor,
                                DataLancamento,
                                DataVencimento
                                FROM Responsaveis";
        using (SqlDataReader reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                var pagamento = new Pagamento()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    IdAluguel = reader.GetInt32(reader.GetOrdinal("IdAluguel")),
                    IdStatus = reader.GetInt32(reader.GetOrdinal("IdStatus")),
                    IdFormaPagamento = reader.GetInt32(reader.GetOrdinal("IdFormaPagamento")),
                    Valor = reader.GetDecimal(reader.GetOrdinal("Valor")),
                    DataLancamento = reader.GetDateTime(reader.GetOrdinal("DataLancamento")),
                    DataVencimento = reader.GetDateTime(reader.GetOrdinal("DataVencimento")),
                };
                pagamentos.Add(pagamento);
            }
        }
        dbconnection.Close();
        return pagamentos;
    }
}






