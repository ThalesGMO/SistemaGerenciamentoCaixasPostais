namespace sistemaGerenciamentoCaixasPostais.Models;

public class CaixaValorHistorico
{
    public CaixaValorHistorico(){}
    public CaixaValorHistorico(int id, int idCaixa, decimal valor, DateTime dataInicioValor, DateTime dataFimValor)
    {
        Id = Id;
        IdCaixa = idCaixa;
        Valor = valor;
        DataInicioValor = dataInicioValor;
        DataFimValor = dataFimValor;
    }
    public int Id { get; set; }
    public int IdCaixa { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataInicioValor { get; set; }
    public DateTime DataFimValor { get; set; }
}