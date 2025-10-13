using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;

namespace sistemaGerenciamentoCaixasPostais.Models;

public class Email(string email)
{
    private string email;

    public string construct(string email)
    {
        Validate(email);
        return email;
    }

    private void Validate(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException(message: "meus bagos");
    }
}