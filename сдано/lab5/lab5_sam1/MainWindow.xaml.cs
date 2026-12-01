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

namespace lab5_sam1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            string login = Login.Text;
            string password = Password.Password;



            if (password.Length == login.Length * 2 && !string.IsNullOrEmpty(login)
                && !string.IsNullOrEmpty(password))
            {
                string first = password.Substring(0, login.Length);
                string second = password.Substring(login.Length);

                string revers = new string(login.Reverse().ToArray()).ToUpper();

                if (first == login && second == revers)
                {
                    btn.Content = "Успешно!";
                    return;
                }
            }
            btn.Content = "Ошибка!";
        }
    }
}
