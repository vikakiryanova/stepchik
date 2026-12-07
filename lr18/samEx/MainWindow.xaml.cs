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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace samEx
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            double windowWidth = this.ActualWidth;
            double windowHeight = this.ActualHeight;
            double buttonWidth = button.ActualWidth;
            double buttonHeight = button.ActualHeight;


            double maxX = windowWidth - buttonWidth - 10;
            double maxY = windowHeight - buttonHeight - 10;

            if (maxX <= 0 || maxY <= 0) return;

            double newX = 10 + random.NextDouble() * (maxX - 10);
            double newY = 10 + random.NextDouble() * (maxY - 10);


            DoubleAnimation moveX = new DoubleAnimation
            {
                To = newX,
                Duration = TimeSpan.FromMilliseconds(500), 
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } 
            };

            DoubleAnimation moveY = new DoubleAnimation
            {
                To = newY,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };


            ButtonTransform.BeginAnimation(TranslateTransform.XProperty, moveX);
            ButtonTransform.BeginAnimation(TranslateTransform.YProperty, moveY);
        }
    }
}
