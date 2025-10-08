namespace sistemaGerenciamentoCaixasPostais.Models;

public class PagamentoStatus
{
    public PagamentoStatus(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }
    public int Id { get; set; }
    public string Nome { get; set; }
}
