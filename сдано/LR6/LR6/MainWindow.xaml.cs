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

namespace LR6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainPage());
        }



        private void Button_Click_TextBox(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TextBoxPage());

        }

        private void Button_Click_Main(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());

        }

        private void Button_Click_Sam(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SamPage());

        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            TitleText.Text = ((Page)e.Content).Title;
        }
    }
}
