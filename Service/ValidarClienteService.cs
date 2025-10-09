using System.Reflection.Metadata.Ecma335;

namespace sistemaGerenciamentoCaixasPostais.Service;

using sistemaGerenciamentoCaixasPostais.Repository;
using sistemaGerenciamentoCaixasPostais.Models;

public class ValidarCliente
{
    public static bool VerificarExistencia(string cpfCnpj)
    {
        IEnumerable<Cliente> clientes = ClienteRepository.Buscar();

        foreach (Cliente cliente in clientes)
        {
            if (cliente.CpfCnpj.Equals(cpfCnpj))
            {
                return true;
            }
        }
        return false;
    }
}