using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace ex2
{
    /// <summary>
    /// Interaction logic for ShopWindow.xaml
    /// </summary>
    public partial class ShopWindow : Window
    {
        private Clicker _clicker;

        public ShopWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _clicker = this.DataContext as Clicker;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (_clicker != null)
                _clicker.BuyUpgradeClick();
        }

        private void Button_Auto_Click(object sender, RoutedEventArgs e)
        {
            if (_clicker != null)
                _clicker.BuyUpgradeAutoClick();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
