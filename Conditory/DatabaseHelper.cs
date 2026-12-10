using System.Data.SqlClient;
using System.Diagnostics;

namespace Conditory
{
    public static class DatabaseHelper
    {
        // Строка подключения к локальной базе данных (LocalDB)
        public static string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=ConditoryDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    Debug.WriteLine("✅ Подключение к базе данных успешно!");
                    return true;
                }
                catch (SqlException ex)
                {
                    Debug.WriteLine($"❌ Ошибка подключения к БД: {ex.Message}");
                    return false;
                }
            }
        }
    }
}