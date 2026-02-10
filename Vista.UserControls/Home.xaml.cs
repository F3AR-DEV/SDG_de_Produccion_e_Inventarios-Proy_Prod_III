using Software_de_Producción.Vista;
using System.Windows;
using System.Windows.Controls;

namespace WPFModernVerticalMenu.Pages
{
    /// <summary>
    /// Lógica de interacción para Home.xaml
    /// </summary>
    public partial class Home : Page
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("Autor:\n" + "Fredd Enderson Aviléz Romero");
            VentanaDevs ventanaDevs = new VentanaDevs();
            ventanaDevs.Show();
        }
    }
}
