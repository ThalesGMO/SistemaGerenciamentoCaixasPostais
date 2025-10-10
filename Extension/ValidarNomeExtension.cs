namespace sistemaGerenciamentoCaixasPostais.Extension;

public class ValidarNome
{
    public static bool ValidarNomeVazio(string nome)
    {
        return string.IsNullOrWhiteSpace(nome);
    }

}