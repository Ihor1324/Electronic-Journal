
using Microsoft.Data.SqlClient;

namespace Electronic_Journal.Data
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            "Data Source=localhost;" +
            "Initial Catalog=Electronic Journal;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                }

                message = "Підключення до бази даних успішне!";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
