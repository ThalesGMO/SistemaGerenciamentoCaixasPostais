namespace sistemaGerenciamentoCaixasPostais.Extension;

public class ValidateName
{
    public static bool ValidarNomeVazio(string nome)
    {
        return string.IsNullOrWhiteSpace(nome);
    }

}