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

namespace ex2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Label btn = (Label)sender;
            DragDrop.DoDragDrop(btn, btn.Content, DragDropEffects.All);
        }

        private void Label_Drop(object sender, DragEventArgs e)
        {
            string element = e.Data.GetData(DataFormats.Text).ToString();
            Control control = null;
            switch (element)
            {
                case "Button":
                    control = new Button() { Content = "Button" };
                    break;
                case "Label":
                    control = new Label() { Content = "Hello world!" };
                    break;
            }

                control.Width = 200;
                control.Height = 100;
                Point point = e.GetPosition((IInputElement)sender);
                control.Margin = new Thickness(point.X, point.Y, 0, 0);
                control.HorizontalAlignment = HorizontalAlignment.Left;
                control.VerticalAlignment = VerticalAlignment.Top;
                ((Grid)sender).Children.Add(control);
            }
    }
}
