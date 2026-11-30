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
using System.Windows.Shapes;

namespace LR8
{
    /// <summary>
    /// Логика взаимодействия для NameDialog.xaml
    /// </summary>
    public partial class NameDialog : Window
    {

        public string first_name { get; set; }
        public string second_name { get; set; }
        public string patronymic_name { get; set; }
        public DateTime birthday { get; set; }
        public NameDialog()
        {
            InitializeComponent();
        }

        private void Ok_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            first_name = First_name.Text;
            second_name = Second_name.Text;
            patronymic_name = Patronymic_name.Text;
            birthday = birthday_dp.SelectedDate.Value;
            Close();
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public string Age_Of_Person()
        {
            string age = "";
            if (birthday > DateTime.Now)
            {
                return "Еще не родился(лась)";
            }
            if (DateTime.Now >= birthday &&
                ((DateTime.Now.Year - birthday.Year) == 0 ||
                ((DateTime.Now.Year - birthday.Year) == 1 &&
                  (DateTime.Now.Month < birthday.Month ||
                    (DateTime.Now.Month == birthday.Month && DateTime.Now.Day < birthday.Day)))))
            {
                age = "0";
            }
            else if ((DateTime.Now.Month < birthday.Month) ||
                ((DateTime.Now.Month == birthday.Month) &&
                (DateTime.Now.Day < birthday.Day)))
            {
                age = (DateTime.Now.Year - birthday.Year - 1).ToString();
            }

            else
            {
                age = (DateTime.Now.Year - birthday.Year).ToString();
            }
            return age + getEndAge(age);
        }

        public string getEndAge(string age)
        {
            string end = "";
            if (int.Parse(age) % 10 == 1 && int.Parse(age) != 11)
            {
                end = " год";
            }
            else if (int.Parse(age) % 10 == 2 || int.Parse(age) % 10 == 3 ||
                int.Parse(age) % 10 == 4 && int.Parse(age) != 12 &&
                int.Parse(age) != 13 && int.Parse(age) != 14)
            {
                end = " года";
            }

            else
            {
                end = " лет";
            }
            return end;
        }
    }
}
