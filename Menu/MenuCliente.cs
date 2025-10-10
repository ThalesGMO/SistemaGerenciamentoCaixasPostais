using System.ComponentModel.DataAnnotations;
using sistemaGerenciamentoCaixasPostais.Models;
using sistemaGerenciamentoCaixasPostais.Extension;
using sistemaGerenciamentoCaixasPostais.Repository;

namespace sistemaGerenciamentoCaixasPostais.Menu;

public class MenuCliente
{
    private readonly ClienteRepository clienteRepository = new ClienteRepository();
    Cliente cliente = new Cliente();
    public void AdicionarCliente(Cliente cliente)
    {
        Console.Clear();
        Console.WriteLine("Digite o nome do cliente");
        string nome = Console.ReadLine();
        bool nomeEmBranco = cliente.VerificarNomeVazio(nome);

        ValidarNome validarNome = new ValidarNome();
        bool nomeVazio = 

        if (nomeEmBranco == true)
        {
            Console.WriteLine("O Nome do cliente não pode ser vazio");
            return;
        }
        cliente.Nome = nome; 

        Console.Clear();
        Console.WriteLine("Digite o Cpf ou Cnpj do cliente:");
        string cpfCnpj = Console.ReadLine();
        
        bool verificarCpf = cliente.VerificarCpf(cpfCnpj);
        if (verificarCpf == true)
        {
            Console.WriteLine("Insira um Cpf ou Cnpj válido");
            return;
        }

        bool cpfCadastrado = clienteRepository.CpfJaExiste(cpfCnpj);
        if (cpfCadastrado)
        {
            Console.WriteLine("Esse CPF/CNPJ já está cadastrado no sistema");
            return;
        }
        cliente.CpfCnpj = cpfCnpj;

        Console.Clear();
        Console.WriteLine("Digite telefone do cliente:");
        string telefone = Console.ReadLine();
        cliente.Telefone = telefone;

        Console.Clear();
        Console.WriteLine("Digite a razão social da empresa");
        string razaoSocial = Console.ReadLine();
        bool razaoSocialEmBranco = cliente.VerificarNomeVazio(razaoSocial);

        if (razaoSocialEmBranco == true)
        {
            Console.WriteLine("A razão social não pode ser vazio");
            return;
        }
        cliente.RazaoSocial = razaoSocial;

        Console.Clear();
        Console.WriteLine("Digite o Email do cliente");
        string email = Console.ReadLine();

        bool validarEmail = cliente.VerificarEmai(email);
        if (validarEmail == true)
        {
            Console.WriteLine("O Email não pode ser vazio");
            return;
        }
        cliente.Email = email;

        clienteRepository.Inserir(cliente);
        Console.WriteLine("Cliente inserido com sucesso");
    }
}







