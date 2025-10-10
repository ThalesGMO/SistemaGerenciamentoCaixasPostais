using System.Reflection.Metadata.Ecma335;

namespace sistemaGerenciamentoCaixasPostais.Models;

public class Cliente
{
    public Cliente(){}
    public Cliente(int id, string nome, string razaoSocial, string telefone, string email, string cpfCnpj)
    {
        Id = id;
        Nome = nome;
        RazaoSocial = razaoSocial;
        Telefone = telefone;
        Email = email;
        CpfCnpj = cpfCnpj;
    }

    public int Id { get; set; }
    public string Nome { get; set; }
    public string RazaoSocial { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }
    public string CpfCnpj { get; set; }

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
