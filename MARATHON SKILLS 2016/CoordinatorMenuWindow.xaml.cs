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
    /// Логика взаимодействия для CoordinatorMenuWindow.xaml
    /// </summary>
    public partial class CoordinatorMenuWindow : Window
    {
        public CoordinatorMenuWindow()
        {
            InitializeComponent();
        }

        private void Runners_Click(object sender, RoutedEventArgs e)
        {
            ManageRunnersWindow manageRunners = new ManageRunnersWindow();
            manageRunners.Show();
            this.Close();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void Sponsors_Click(object sender, RoutedEventArgs e)
        {
            // Теперь эта кнопка открывает отчет
            MySponsorWindow sponsorshipWin = new MySponsorWindow();
            sponsorshipWin.Show();
            this.Close();
        }
        private void Volunteers_Click(object sender, RoutedEventArgs e)
        {
            // 1. Создаем объект окна управления волонтерами
            VolunteersManagementWindow volunteersWin = new VolunteersManagementWindow();

            // 2. Показываем его
            volunteersWin.Show();

            // 3. Закрываем текущее меню координатора
            this.Close();
        }
    }
}
