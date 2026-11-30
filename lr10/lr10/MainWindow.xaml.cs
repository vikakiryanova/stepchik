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
using System.ComponentModel;

namespace lr10
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Phone myPhone { get; set; } = new Phone("13 Pro Max", "IPhone", 130000);
        public MainWindow()
        {
            InitializeComponent();
            DataContext = myPhone;
        }

        private void ChangePrice_Click(object sender, RoutedEventArgs e)
        {
            myPhone.Price = 150000;
        }
    }
}
