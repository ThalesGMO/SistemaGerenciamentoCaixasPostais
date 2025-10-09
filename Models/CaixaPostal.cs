namespace sistemaGerenciamentoCaixasPostais.Models;

public class CaixaPostal
{
    public CaixaPostal(){}
    public CaixaPostal(int id, int idStatus, string identificador)
    {
        Id = id;
        IdStatus = idStatus;
        Identificador = identificador;
    }
    public int Id { get; set; }
    public int IdStatus { get; set; } 
    public string Identificador { get; set; }
}