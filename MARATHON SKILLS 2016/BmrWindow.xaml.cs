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

namespace MARATHON_SKILLS_2016
{
    /// <summary>
    /// Логика взаимодействия для BmrWindow.xaml
    /// </summary>
    public partial class BmrWindow : Window
    {
        public BmrWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double w = double.Parse(txtWeight.Text);
                double h = double.Parse(txtHeight.Text);
                double a = double.Parse(txtAge.Text);
                // Формула Миффлина-Сан Жеора
                double bmr = (10 * w) + (6.25 * h) - (5 * a);
                if (rbMale.IsChecked == true) bmr += 5; else bmr -= 161;

                lblResult.Text = $"Ваш BMR: {bmr:F0} ккал";
            }
            catch { MessageBox.Show("Введите числа!"); }
        }
    }
}
