namespace sistemaGerenciamentoCaixasPostais.models;

public class Aluguel
{
    public Aluguel(int id, int idCaixa, int idCliente, int idResponsavel, int idStatus, DateOnly dataInicio, DateOnly dataFim)
    {
        Id = id;
        IdCaixa = idCaixa;
        IdCliente = idCliente;
        IdResponsavel = idResponsavel;
        IdStatus = idStatus;
        DataInicio = dataInicio;
        DataFim = dataFim; 
    }
    public int Id { get; set; }
    public int IdCaixa { get; set; }
    public int IdCliente { get; set; }
    public int IdResponsavel { get; set; }
    public int IdStatus { get; set; }
    public DateOnly DataInicio { get; set; }
    public DateOnly DataFim { get; set; }
}