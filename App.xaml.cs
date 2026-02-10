using Software_de_Producción.Data;
using System.Windows;

namespace Software_de_Producción
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Inicializa la base de datos
            SQLiteInitializer.Initialize();


            // Inserta datos iniciales (SEED)
            SQLiteSeed.SeedProductos();
        }
    }
}
