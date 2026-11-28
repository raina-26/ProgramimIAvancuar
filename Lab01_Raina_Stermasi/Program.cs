using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

Console.WriteLine($"Environment Version: {Environment.Version}");

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string connString = config.GetConnectionString("StudentDB") ;

string query = "select count(*) from studentet;";

SqlConnection conn = new SqlConnection(connString);

using (conn) {
    SqlCommand cmd = new SqlCommand(query, conn);
    conn.Open();

    object result = cmd.ExecuteScalar();

    Console.WriteLine($"Tabela Studentet ka {result} rekorde");

}
