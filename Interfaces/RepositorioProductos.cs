using Software_de_Producción.Data;
using Software_de_Producción.Modelo;
using SpreadsheetLight;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace Software_de_Producción.Controlador
{
    public class RepositorioProductos : IRepositorio<Producto>
    {
        // ======================
        // READ
        // ======================
        public List<Producto> Read
        {
            get
            {
                List<Producto> datos = new List<Producto>();

                using (var conn = SQLiteDb.GetConnection())
                {
                    string sql = "SELECT * FROM Producto";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            datos.Add(new Producto
                            {
                                id = reader["id"].ToString(),
                                nombre = reader["nombre"].ToString(),
                                inventario = Convert.ToInt32(reader["inventario"]),
                                precioDeVenta = Convert.ToDouble(reader["precioVenta"]),
                                precioDeCompra = Convert.ToDouble(reader["precioCompra"]),
                                TotalPrecioCompra = Convert.ToDouble(reader["totalCompra"])
                            });
                        }
                    }
                }
                return datos;
            }
        }

        // ======================
        // BUSCAR
        // ======================
        public List<Producto> Buscar(Producto nombreP)
        {
            return Read
                .Where(p => p.nombre.ToUpper().Contains(nombreP.nombre.ToUpper()))
                .ToList();
        }

        // ======================
        // CREATE
        // ======================
        public bool Crear(Producto entidad)
        {
            entidad.id = Guid.NewGuid().ToString();
            entidad.TotalPrecioCompra =
                entidad.calcularTotalCompra(entidad.inventario, entidad.precioDeCompra);

            try
            {
                using (var conn = SQLiteDb.GetConnection())
                {
                    string sql = @"INSERT INTO Producto
                    (id,nombre,inventario,precioVenta,precioCompra,totalCompra)
                    VALUES (@id,@nombre,@inv,@pv,@pc,@total)";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", entidad.id);
                        cmd.Parameters.AddWithValue("@nombre", entidad.nombre);
                        cmd.Parameters.AddWithValue("@inv", entidad.inventario);
                        cmd.Parameters.AddWithValue("@pv", entidad.precioDeVenta);
                        cmd.Parameters.AddWithValue("@pc", entidad.precioDeCompra);
                        cmd.Parameters.AddWithValue("@total", entidad.TotalPrecioCompra);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ======================
        // UPDATE
        // ======================
        public bool Editar(Producto entidad)
        {
            try
            {
                using (var conn = SQLiteDb.GetConnection())
                {
                    string sql = @"UPDATE Producto SET
                        nombre=@nombre,
                        inventario=@inv,
                        precioVenta=@pv,
                        precioCompra=@pc,
                        totalCompra=@total
                        WHERE id=@id";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", entidad.id);
                        cmd.Parameters.AddWithValue("@nombre", entidad.nombre);
                        cmd.Parameters.AddWithValue("@inv", entidad.inventario);
                        cmd.Parameters.AddWithValue("@pv", entidad.precioDeVenta);
                        cmd.Parameters.AddWithValue("@pc", entidad.precioDeCompra);
                        cmd.Parameters.AddWithValue("@total", entidad.TotalPrecioCompra);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ======================
        // DELETE ALL
        // ======================
        public bool Eliminar()
        {
            try
            {
                using (var conn = SQLiteDb.GetConnection())
                {
                    string sql = "DELETE FROM Producto";
                    new SQLiteCommand(sql, conn).ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ======================
        // DELETE BY ID
        // ======================
        public bool EliminarPorID(Producto entidad)
        {
            try
            {
                using (var conn = SQLiteDb.GetConnection())
                {
                    string sql = "DELETE FROM Producto WHERE id=@id";
                    var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", entidad.id);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ======================
        // BULK INSERT
        // ======================
        public bool BulkCreate(List<Producto> lista)
        {
            try
            {
                using (var conn = SQLiteDb.GetConnection())
                using (var tx = conn.BeginTransaction())
                {
                    foreach (var p in lista)
                    {
                        Crear(p);
                    }
                    tx.Commit();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ======================
        // IMPORTAR EXCEL
        // ======================
        public List<Producto> ImportarDatos(string patharchivo)
        {
            SLDocument sl = new SLDocument(patharchivo);
            int irow = 2;
            List<Producto> lista = new List<Producto>();

            while (!string.IsNullOrEmpty(sl.GetCellValueAsString(irow, 1)))
            {
                Producto p = new Producto();
                p.id = Guid.NewGuid().ToString();
                p.nombre = sl.GetCellValueAsString(irow, 1);
                p.inventario = int.Parse(sl.GetCellValueAsString(irow, 2));
                p.precioDeVenta = double.Parse(sl.GetCellValueAsString(irow, 3));
                p.precioDeCompra = double.Parse(sl.GetCellValueAsString(irow, 4));
                p.TotalPrecioCompra =
                    p.calcularTotalCompra(p.inventario, p.precioDeCompra);

                if (p.ValidandoNombres(p, lista))
                    lista.Add(p);

                irow++;
            }
            return lista;
        }
        // ======================
        // CALCULAR DATOS
        // ======================
        public void calcularDatosRelevantes(System.Windows.Controls.TextBlock tbProductos, System.Windows.Controls.TextBlock tbTotales, System.Windows.Controls.TextBlock tbCostoTotalCompra, System.Windows.Controls.TextBlock tbcMasExistencias)
        {
            try
            {
                var lista = Read;
                if (lista.Count > 0)
                {
                    tbProductos.Text = lista.Count.ToString();
                    tbTotales.Text = lista.Sum(x => x.inventario).ToString();
                    tbCostoTotalCompra.Text = lista.Sum(x => x.TotalPrecioCompra).ToString("C");

                    var masExistencias = lista.OrderByDescending(x => x.inventario).FirstOrDefault();
                    tbcMasExistencias.Text = masExistencias != null ? masExistencias.nombre : "N/A";
                }
                else
                {
                    tbProductos.Text = "0";
                    tbTotales.Text = "0";
                    tbCostoTotalCompra.Text = "$0.00";
                    tbcMasExistencias.Text = "N/A";
                }
            }
            catch (Exception)
            {
                // Manejo de errores silencioso para no romper la UI
            }
        }
    }
}
