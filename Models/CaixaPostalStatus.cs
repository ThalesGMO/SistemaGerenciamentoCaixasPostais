namespace sistemaGerenciamentoCaixasPostais.Models;

public class CaixasPostaisStatus
{
    public CaixasPostaisStatus(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }
    public int Id { get; set; }
    public string Nome { get; set; }
}
