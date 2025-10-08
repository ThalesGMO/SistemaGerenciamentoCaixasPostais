using System.ComponentModel.DataAnnotations;
using sistemaGerenciamentoCaixasPostais.Models;
using sistemaGerenciamentoCaixasPostais.Extension;
using sistemaGerenciamentoCaixasPostais.Service;

namespace sistemaGerenciamentoCaixasPostais.Menu;

public class MenuCliente
{
    public void AdicionarCliente(Cliente cliente)
    {
        Console.Clear();
        Console.WriteLine("Digite o Cpf ou Cnpj do cliente:");
        string cpfCnpj = Console.ReadLine();
        ValidarCliente.VerificarExistencia(cpfCnpj);
        Console.WriteLine(cpfCnpj);

        Console.WriteLine("Digite telefone do cliente:");
        string telefone = Console.ReadLine();
        string telefoneFormatado = FormatacaoTelefone.FormatarTelefone(telefone);
        Console.WriteLine(telefoneFormatado);
    }
}




