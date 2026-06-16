using Microsoft.Data.SqlClient;

namespace ayurvedic_profile_managment_system
{
    public class Database
    {
        string connection_string = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ayurvedic-system;Integrated Security=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connection_string);
        }
    }
}
