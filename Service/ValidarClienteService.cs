namespace sistemaGerenciamentoCaixasPostais.Service;

using sistemaGerenciamentoCaixasPostais.Repository;
using sistemaGerenciamentoCaixasPostais.Models;

public class ValidarCliente
{
    public static string VerificarExistencia(string cpfCnpj)
    {
        IEnumerable<Cliente> clientes = ClienteRepository.Buscar();

        foreach (Cliente cliente in clientes)
        {
            if (cliente.CpfCnpj.Equals(cpfCnpj))
            {
                Console.WriteLine("Cliente já cadastrado com esse cpf");
                Console.ReadKey();
            }
            else
            Console.WriteLine("Damiani é gay");
        }
        return cpfCnpj;
    }
}