using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ex3
{
    public class Client
    {
        public string Fio {  get; set; }
        public string Seria_pasporta { get; set; }
        public string Nomer_pasporta { get; set; }

        public Client(string fio, string seria_Pasporta, string nomer_pasporta)
        {
            Fio = fio;
            Seria_pasporta = seria_Pasporta;
            Nomer_pasporta = nomer_pasporta;
        }
    }
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string Fio = fio.Text.ToString().Trim();
            string Seria_pasporta = seria_pasporta.Text.ToString().Trim();
            string Nomer_pasporta = nomer_pasporta.Text.ToString().Trim();
            Client client = new Client(Fio, Seria_pasporta, Nomer_pasporta);
            var window = new InfoWindow(client);
            window.Show();
            this.Hide();
        }

        private void Fio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsLetter(e.Text[0])) e.Handled = true;
        }

        private void OnlyNumbers_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text[0])) e.Handled = true;
        }
    }
}
