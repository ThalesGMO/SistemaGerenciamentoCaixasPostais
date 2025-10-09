namespace sistemaGerenciamentoCaixasPostais.Models;

public class Pagamento
{
    public Pagamento(){}
    public Pagamento(int id, int idAluguel, int idStatus, int idFormaPagamento, decimal valor, DateTime dataLancamento, DateTime dataVencimento)
    {
        Id = id;
        IdAluguel = idAluguel;
        IdStatus = idStatus;
        IdFormaPagamento = idFormaPagamento;
        Valor = valor;
        DataLancamento = dataLancamento;
        DataVencimento = dataVencimento;
    }

    public int Id { get; set; }
    public int IdAluguel { get; set; }
    public int IdStatus { get; set; }
    public int IdFormaPagamento { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataLancamento { get; set; }
    public DateTime DataVencimento { get; set; }
}