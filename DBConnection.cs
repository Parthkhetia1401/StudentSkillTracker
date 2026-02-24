using System.Data.SqlClient;

namespace GandmaroKA
{
    public class DbConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                "Data Source=.\\SQLEXPRESS;Initial Catalog=StudentSkillDB;Integrated Security=True;TrustServerCertificate=True;";

            return new SqlConnection(connectionString);
        }
    }
}