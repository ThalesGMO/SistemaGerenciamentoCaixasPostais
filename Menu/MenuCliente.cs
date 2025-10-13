using System.ComponentModel.DataAnnotations;
using sistemaGerenciamentoCaixasPostais.Models;
using sistemaGerenciamentoCaixasPostais.Extension;
using sistemaGerenciamentoCaixasPostais.Repository;

namespace sistemaGerenciamentoCaixasPostais.Menu;

public class MenuCliente
{
    Cliente cliente = new Cliente();
    private readonly ClienteRepository clienteRepository = new ClienteRepository();
    public void AdicionarCliente(Cliente cliente)
    {
        Console.Clear();
        Console.WriteLine("Digite o nome do cliente");
        string nome = Console.ReadLine();
        bool nomeEmBranco = cliente.VerificarNomeVazio(nome);

        if (nomeEmBranco == true)
        {
            Console.WriteLine("Nome não pode ser em branco");
            return;
        }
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

        Console.Clear();
        Console.WriteLine("Digite telefone do cliente:");
        string telefone = Console.ReadLine();

        Console.Clear();
        Console.WriteLine("Digite a razão social da empresa");
        string razaoSocial = Console.ReadLine();
        bool razaoSocialEmBranco = cliente.VerificarNomeVazio(razaoSocial);

        if (razaoSocialEmBranco == true)
        {
            Console.WriteLine("A razão social não pode ser vazio");
            return;
        }

        Console.Clear();
        Console.WriteLine("Digite o Email do cliente");
        string email = Console.ReadLine();
        Email validEmail = new Email(email);
        email = validEmail.ToString();
        Console.WriteLine(validEmail.ToString());

        cliente.Nome = nome;
        cliente.RazaoSocial = razaoSocial;
        cliente.Email = email;
        cliente.CpfCnpj = cpfCnpj;
        cliente.Telefone = telefone;

        clienteRepository.Inserir(cliente);
        Console.WriteLine("Cliente inserido com sucesso");
    }
}







