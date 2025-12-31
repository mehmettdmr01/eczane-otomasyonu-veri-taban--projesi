using System.Data.SqlClient;

namespace PharmacyOtomation
{
    public static class SqlHelper
    {
       
        public static string connectionString = "Data Source=OMER\\SQLEXPRESS;Initial Catalog=PharmacyAutomationDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}