using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace ex4
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        ObservableCollection<User> users = new ObservableCollection<User>() {
        new User(){FirstName="Petr", LastName="Petrov", BirthDate= new DateTime(2001,09,11)},
        new User(){FirstName="Anton", LastName="Klimov", BirthDate= new DateTime(2001,11,11)},
        new User(){FirstName="Karina", LastName="Limonova", BirthDate= new DateTime(2001,04,20)},
        };
        public MainWindow()
        {
            InitializeComponent();
            usersDataTable.ItemsSource = users;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            users.Add(new User() { FirstName = "Новый", LastName = "Человек", BirthDate = DateTime.Now });
            usersDataTable.Items.Refresh();
        }
    }
}
