using Software_de_Producción.Modelo;
using System;
using System.Data.SQLite;

namespace Software_de_Producción.Data
{
    public static class SQLiteSeed
    {
        public static void SeedProductos()
        {
            using (var conn = SQLiteDb.GetConnection())
            {
                // 1️⃣ Verificamos si ya existen productos
                string checkSql = "SELECT COUNT(*) FROM Producto";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    long count = (long)checkCmd.ExecuteScalar();

                    // Si ya hay datos, NO volvemos a insertar
                    if (count > 0)
                        return;
                }

                // 2️⃣ Insertamos datos iniciales (SEED)
                string insertSql = @"
                INSERT INTO Producto
                (id, nombre, inventario, precioVenta, precioCompra, totalCompra)
                VALUES
                (@id, @nombre, @inv, @pv, @pc, @total);
                ";

                using (var cmd = new SQLiteCommand(insertSql, conn))
                {
                    // Producto 1
                    Insert(cmd,
                        "Coca Cola 1L",
                        50,
                        35,
                        22
                    );

                    // Producto 2
                    Insert(cmd,
                        "Pepsi 1L",
                        40,
                        32,
                        20
                    );

                    // Producto 3
                    Insert(cmd,
                        "Arroz 1kg",
                        100,
                        28,
                        18
                    );

                    // Producto 4
                    Insert(cmd,
                        "Azúcar 1kg",
                        80,
                        26,
                        17
                    );
                }
            }
        }

        // Método helper para insertar productos
        private static void Insert(
            SQLiteCommand cmd,
            string nombre,
            int inventario,
            double precioVenta,
            double precioCompra)
        {
            string id = Guid.NewGuid().ToString();
            double totalCompra = inventario * precioCompra;

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@inv", inventario);
            cmd.Parameters.AddWithValue("@pv", precioVenta);
            cmd.Parameters.AddWithValue("@pc", precioCompra);
            cmd.Parameters.AddWithValue("@total", totalCompra);

            cmd.ExecuteNonQuery();
        }
    }
}
