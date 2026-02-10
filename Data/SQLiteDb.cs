using System.Data.SQLite;

namespace Software_de_Producción.Data
{
    public static class SQLiteDb
    {
        private static string connectionString =
            "Data Source=Inventario.db;Version=3;";

        // Abre y retorna una conexión SQLite
        public static SQLiteConnection GetConnection()
        {
            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
