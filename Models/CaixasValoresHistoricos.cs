namespace sistemaGerenciamentoCaixasPostais.models;

public class CaixasValoresHistoricos
{
    public CaixasValoresHistoricos(int id, int idCaixa, decimal valor, DateOnly dataInicioValor, DateOnly dataFimValor)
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
    public DateOnly DataInicioValor { get; set; }
    public DateOnly DataFimValor { get; set; }
}