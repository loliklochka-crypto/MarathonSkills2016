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
    /// Логика взаимодействия для VolunteersManagementWindow.xaml
    /// </summary>
    public partial class VolunteersManagementWindow : Window
    {
        public VolunteersManagementWindow()
        {
            InitializeComponent();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void LoadVolunteers()
        {
            using (var db = new MarafonSkillsEntities())
            {
                var list = db.Volunteer.ToList();
                dgVolunteers.ItemsSource = list.OrderBy(v => v.FirstName).ToList();
            }
        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно импорта
            ImportVolunteersWindow importWin = new ImportVolunteersWindow();
            importWin.ShowDialog(); // ShowDialog заблокирует список, пока ты не закроешь импорт

            // Когда окно импорта закроется, обновляем таблицу, чтобы увидеть новых людей
            LoadVolunteers();
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Возвращаемся в меню координатора
            CoordinatorMenuWindow win = new CoordinatorMenuWindow();
            win.Show();
            this.Close();
        }
    }
}
