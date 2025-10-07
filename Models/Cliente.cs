namespace sistemaGerenciamentoCaixasPostais.models;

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
}
