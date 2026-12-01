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

namespace lab5_sam2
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

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            Random rand = new Random();
            
            double maxleft = this.ActualWidth - btn.ActualWidth - 50;
            double maxtop = this.ActualHeight - btn.ActualHeight - 50;

            double newleft = rand.Next(0, (int)maxleft);
            double newtop = rand.Next(0, (int)maxtop);

            btn.Margin = new Thickness(newleft, newtop, 0, 0);

        }
    }
}
