using sistemaGerenciamentoCaixasPostais.Models;
using sistemaGerenciamentoCaixasPostais.Repository;
using sistemaGerenciamentoCaixasPostais.Extension;

namespace sistemaGerenciamentoCaixasPostais.Menu;

public class MenuResponsavel
{
    private readonly ResponsavelRepository responsavelRepository = new ResponsavelRepository();
    Responsavel Responsavel = new Responsavel();
    public void AdicionarResponsavel()
    {
        Console.Clear();
        Console.WriteLine("Cadastro de Cliente");
        Console.WriteLine("Digite o nome do Responsável");
        string nome = Console.ReadLine();

        bool nomeVazio = Responsavel.VerificarNomeVazio(nome);
        if (nomeVazio == true)
        {
            Console.WriteLine("Nome não pode ser vazio");
            return;
        }

        bool nomeEmBranco = ValidarNome.ValidarNomeVazio(nome);
        if (nomeEmBranco == true)
        {
            
        }

        Console.Clear();
        Console.WriteLine("Digite o Cpf do Responsavel");
        string cpf = Console.ReadLine();

        bool validarCpf = Responsavel.VerificarCpf(cpf);
        if (validarCpf == true)
        {
            Console.WriteLine("Cpf Inválido");
            return;
        }






    }
}