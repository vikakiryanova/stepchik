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

namespace ex4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class User
    {
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public bool IsLessNull => Balance <= 0;
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<User> users = new List<User>()
            {
                new User { Name = "Иван", Balance = 1500 },
                new User { Name = "Петр", Balance = 0 },
                new User { Name = "Анна", Balance = -50 },
                new User { Name = "Мария", Balance = 300 }
            };

            UsersGrid.ItemsSource = users;
        }

        private void UsersGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                UsersGrid.Items.Refresh();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }
    }
}
