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

namespace ex
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            var list = new ObservableCollection<Client>()
            {
                new Client(1, "Петр", "Петров", "Умею создавать шаблоны WPF", Colors.Blue,
                new ObservableCollection<string>{"Музыка","Кино"}),
                new Client(2, "Василий", "Пупкин", "Умею кататься на лыжах", Colors.Pink,
                new ObservableCollection<string>{"Премиум банк","Умный дом"}),
                new Client(3, "Екатерина", "Кашина", "Сдал на права с первого раза", Colors.Aqua,
                new ObservableCollection<string>{"Кино","Музыка", "Иностранные языки"}),
                new Client(4, "Сергей", "Котов", "Разработчик ПО", Colors.Purple
               ,new ObservableCollection <string> { "Музыка"})
            };
            ClientsList.ItemsSource = list;
            
        }
    }
}
