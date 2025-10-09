using System.ComponentModel.DataAnnotations;
using sistemaGerenciamentoCaixasPostais.Models;
using sistemaGerenciamentoCaixasPostais.Extension;
using sistemaGerenciamentoCaixasPostais.Service;
using sistemaGerenciamentoCaixasPostais.Repository;
using Azure.Core.Pipeline;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

namespace sistemaGerenciamentoCaixasPostais.Menu;

public class MenuCliente
{
    private readonly ClienteRepository clienteRepository = new ClienteRepository();
    public void AdicionarCliente(Cliente cliente)
    {
        // Console.Clear();
        Console.WriteLine("Digite o Cpf ou Cnpj do cliente:");
        string cpfCnpj = Console.ReadLine();
        bool CpfCadastrado = clienteRepository.CpfJaExiste(cpfCnpj);

        if (CpfCadastrado)
        {
            Console.WriteLine("ja tem alguem com esse cpf, cadastro cancelado paizao");
            return;
        }
        else
            Console.WriteLine("beleza, n tem ninguem ainda com esse cpf");


        Console.WriteLine("Digite telefone do cliente:");
        string telefone = Console.ReadLine();
        string telefoneFormatado = FormatacaoTelefone.FormatarTelefone(telefone);
        Console.WriteLine(telefoneFormatado);
    }
}







