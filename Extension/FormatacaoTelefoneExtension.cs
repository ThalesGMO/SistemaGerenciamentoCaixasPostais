namespace sistemaGerenciamentoCaixasPostais.Extension;

public class FormatacaoTelefone
{
    public static string FormatarTelefone(string telefone)
    {
        while (telefone.Length >= 20 || telefone.Length < 9)
        {
            Console.WriteLine("Telefone inválido, tente novamente");
            telefone = Console.ReadLine();
        }
        string novoTelefone = long.Parse(telefone).ToString(@"(00) 0000-0000");
        return novoTelefone;
    }
}


