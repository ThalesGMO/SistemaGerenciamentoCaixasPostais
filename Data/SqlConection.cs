using Microsoft.Data.SqlClient;


public class Dbconnection
{
    public static SqlConnection Getconnection()
    {
        string stringDeConexao = "Server=DESKTOP-TFUGHUK; Database=GestaoCaixasPostais; User Id=sa; Password=123;TrustServerCertificate=True";
        SqlConnection conexao = new SqlConnection(stringDeConexao);
        conexao.Open();
        return conexao;
    }
}