using System;
using Oracle.ManagedDataAccess.Client;

class Program
{
    static void Main()
    {
        string host = "198.51.100.0";           // DB server IP
        string port = "1521";                   // Listener Port
        string serviceName = "FREEPDB1";        // Service Name
        string user = "username";               // Schema Username
        string password = "password";           // Schema Password

        string connectionString = $"User Id={user};Password={password};Data Source={host}:{port}/{serviceName};";

        try
        {
            using (var connection = new OracleConnection(connectionString))
            {
                // Start new session
                connection.Open();
                Console.WriteLine("Connected to Oracle Database");

                // Simple current date query
                string sql = "SELECT sysdate FROM dual";
                using (var cmd = new OracleCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("Oracle SYSDATE: " + reader.GetDateTime(0));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
