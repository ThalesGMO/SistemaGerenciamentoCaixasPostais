namespace sistemaGerenciamentoCaixasPostais.Models;

public class Responsavel
{
    public Responsavel(){}
    public Responsavel(int id, string nome, string telefone, string email)
    {
        Id = id;
        Nome = nome;
        Telefone = telefone;
        Email = email;
    }
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }

    public bool VerificarNomeVazio(string nome)
    {
        return string.IsNullOrWhiteSpace(nome);
    }

    public bool VerificarCpf(string cpfCnpj)
    {
        return cpfCnpj.Length > 14 || string.IsNullOrWhiteSpace(cpfCnpj);
    }

    public bool VerificarEmai(string email)
    {
        return string.IsNullOrWhiteSpace(email);
    }
}