using System.Windows;
using System.Windows.Input;

namespace Software_de_Producción.Vista
{
    /// <summary>
    /// Lógica de interacción para VentanaDevs.xaml
    /// </summary>
    public partial class VentanaDevs : Window
    {
        public VentanaDevs()
        {
            InitializeComponent();
            txtdev1.Text = "<Desarrollador>";
            txtdev2.Text = "</Desarrollador>";

        }

        private void Minimizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;

        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
