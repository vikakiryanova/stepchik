using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Xml.Serialization;

namespace lr21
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

        private void OpenTxt_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Текстовые файлы (*.txt;*.csv)|*.txt;*.csv|Все файлы (*.*)|*.*";
            if (ofd.ShowDialog() == true)
            {
                MainTextBox.Text = File.ReadAllText(ofd.FileName);
            }
        }

        private void SaveXml_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(MainTextBox.Text))
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            ConverterData data = new ConverterData();
            data.Lines.AddRange(MainTextBox.Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None));

            XmlSerializer serializer = new XmlSerializer(typeof(ConverterData));

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "XML файлы (*.xml)|*.xml";
            if (sfd.ShowDialog() == true)
            {
                using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                {
                    serializer.Serialize(fs, data);
                }
                MessageBox.Show("Файл успешно сохранен в .xml!");
            }
        }

        private void OpenXml_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "XML файлы (*.xml)|*.xml";
            if (ofd.ShowDialog() == true)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ConverterData));
                try
                {
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                    {
                        ConverterData data = (ConverterData)serializer.Deserialize(fs);
                        MainTextBox.Text = string.Join(Environment.NewLine, data.Lines);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении XML: " + ex.Message);
                }
            }
        }

        private void SaveTxt_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(MainTextBox.Text))
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстовые файлы (*.txt;*.csv)|*.txt;*.csv";
            if (sfd.ShowDialog() == true)
            {
                File.WriteAllText(sfd.FileName, MainTextBox.Text);
                MessageBox.Show("Файл успешно сохранен в .txt!");
            }
        }
    }
}
