namespace sistemaGerenciamentoCaixasPostais;

public class Pagamento
{
    public Pagamento()
    {

    }
    public int Id { get; set; }
    public int IdAluguel { get; set; }
    public int IdStatus { get; set; }
    public int IdFormaPagamento { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataLancamento { get; set; }
    public DateTime DataVencimento { get; set; }
}