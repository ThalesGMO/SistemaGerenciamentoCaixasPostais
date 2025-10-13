using Microsoft.Data.SqlClient;
using sistemaGerenciamentoCaixasPostais.Models;

public static class SqlEmailExtensions
{
    public static Email GetEmail(this SqlDataReader reader, int field)
    {
        return reader.GetFieldValue<Email>(field);
    }

}
