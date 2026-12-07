using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Выберите папку";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string path = dialog.SelectedPath; 

                    System.IO.DirectoryInfo info = new System.IO.DirectoryInfo(path);

                    long totalSize = 0;
                    System.IO.FileInfo[] files = info.GetFiles("*", System.IO.SearchOption.AllDirectories);

                    foreach (System.IO.FileInfo file in files)
                    {
                        totalSize += file.Length; 
                    }

                    double sizeInMb = (double)totalSize / (1024 * 1024);

                    textBlock.Text = $"Название: {info.Name}\nПуть: {info.FullName}\nВремя создания: {info.CreationTime}\nОбщий размер: {sizeInMb:F2} МБ ({totalSize} байт)";
                }
            }
        }
    }
}
