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
    /// Логика взаимодействия для InteractiveMapWindow.xaml
    /// </summary>
    public partial class InteractiveMapWindow : Window
    {
        public InteractiveMapWindow()
        {
            InitializeComponent();
        }

        private void Checkpoint_Click(object sender, RoutedEventArgs e)
        {
            InfoPanel.Visibility = Visibility.Visible;
            string point = (sender as Button).Tag.ToString();

            if (point == "1")
            {
                lblCheckName.Text = "Пункт 1: Мякинино";
                lblServices.Text = "• Напитки\n• Энергетические батончики\n• Медпункт";
            }
            else if (point == "2")
            {
                lblCheckName.Text = "Пункт 2: Красногорск";
                lblServices.Text = "• Туалеты\n• Напитки\n• Вода";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            // Скрываем панель информации
            InfoPanel.Visibility = Visibility.Hidden;
        }
    }
}
