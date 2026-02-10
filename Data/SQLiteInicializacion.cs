using System.Data.SQLite;

namespace Software_de_Producción.Data
{
    public static class SQLiteInitializer
    {
        public static void Initialize()
        {
            using (var conn = SQLiteDb.GetConnection())
            {
                string sql = @"
                CREATE TABLE IF NOT EXISTS Producto (
                    id TEXT PRIMARY KEY,
                    nombre TEXT,
                    inventario INTEGER,
                    precioVenta REAL,
                    precioCompra REAL,
                    totalCompra REAL
                );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
