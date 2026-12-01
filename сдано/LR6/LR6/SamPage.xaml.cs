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
    /// Логика взаимодействия для SamPage.xaml
    /// </summary>
    public partial class SamPage : Page
    {
        public SamPage()
        {
            InitializeComponent();
        }

        private void Button_Click_Back(object sender, RoutedEventArgs e)
        {
            Page page = new Page();

            StackPanel panel = new StackPanel();
            panel.VerticalAlignment = VerticalAlignment.Center;
            panel.HorizontalAlignment = HorizontalAlignment.Center;

            Button btn = new Button();
            btn.Content = "Нажми";
            btn.Width = 100;
            btn.Height = 30;
            panel.Children.Add(btn);
            page.Content = panel;

            SamFrame.Navigate(page);
        }

        private void Button_Click_TextBox(object sender, RoutedEventArgs e)
        {
            Page page = new Page();

            StackPanel panel = new StackPanel();
            panel.VerticalAlignment = VerticalAlignment.Center;
            panel.HorizontalAlignment = HorizontalAlignment.Center;

            TextBox text = new TextBox();
            text.Text = "Это TextBox";
            text.FontSize = 20;
            text.Margin = new Thickness(10);

            panel.Children.Add(text);
            page.Content = panel;
            SamFrame.Navigate(page);
        }

        private void Button_Click_Page(object sender, RoutedEventArgs e)
        {
            SamFrame.Navigate(new NewPage());

        }
    }
}
