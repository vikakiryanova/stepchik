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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ex2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Clicker clicker;
        DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();
            clicker = new Clicker();
            DataContext = clicker;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            clicker.Coins += clicker.CoinsPerClick;
        }

        private void Button_Shop_Click(object sender, RoutedEventArgs e)
        {
            var shop = new ShopWindow();
            shop.DataContext = clicker;
            shop.ShowDialog();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (clicker.CoinsPerSec > 0)
            {
                clicker.Coins += clicker.CoinsPerSec;
            }
        }
    }
}
