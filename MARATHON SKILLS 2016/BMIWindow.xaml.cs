using System;
using System.Windows;
using System.Windows.Media;

namespace MARATHON_SKILLS_2016
{
    public partial class BMIWindow : Window
    {
        public BMIWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double h = double.Parse(txtHeight.Text) / 100;
                double w = double.Parse(txtWeight.Text);
                double bmi = w / (h * h);

                lblBMIValue.Text = bmi.ToString("F1");

                if (bmi < 18.5) { lblBMICategory.Text = "Недостаточный"; lblBMICategory.Foreground = Brushes.Blue; }
                else if (bmi < 25) { lblBMICategory.Text = "Здоровый"; lblBMICategory.Foreground = Brushes.Green; }
                else if (bmi < 30) { lblBMICategory.Text = "Избыточный"; lblBMICategory.Foreground = Brushes.Orange; }
                else { lblBMICategory.Text = "Ожирение"; lblBMICategory.Foreground = Brushes.Red; }
            }
            catch { MessageBox.Show("Введите числа!"); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}