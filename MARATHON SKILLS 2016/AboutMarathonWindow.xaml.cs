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
    /// Логика взаимодействия для AboutMarathonWindow.xaml
    /// </summary>
    public partial class AboutMarathonWindow : Window
    {
        public AboutMarathonWindow()
        {
            InitializeComponent();
        }

        // Метод для кнопки Назад
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Заглушки для остальных кнопок, чтобы проект запустился
        private void MarathonInfo_Click(object sender, RoutedEventArgs e)
        {
            // Если ты еще не создал это окно, можно временно оставить MessageBox
            // new MarathonInfoWindow().Show(); 
            MessageBox.Show("Marathon Skills 2016: Событие пройдет в Сан-Паулу, Бразилия. Дистанции: 42км, 21км и 5км.", "О марафоне");
        }

        private void HowLong_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр нашего упрощенного окна
            HowLongWindow howLongWin = new HowLongWindow();

            // Показываем его
            howLongWin.Show();
        }

        private void PastResults_Click(object sender, RoutedEventArgs e)
        {
            // Если окно результатов готово:
            // new PastResultsWindow().Show();
            MessageBox.Show("Предыдущие результаты: Здесь будет таблица с результатами прошлых лет.", "Результаты");
        }

        private void Bmr_Click(object sender, RoutedEventArgs e)
        {
            BmrWindow bmrWin = new BmrWindow();
            bmrWin.Show();
        }

       


        private void Charity_Click(object sender, RoutedEventArgs e)
        {
            new CharityListWindow().Show();
        }
        private void Bmi_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно BMI, которое мы делали ранее
            BMIWindow bmiWin = new BMIWindow();
            bmiWin.Show();
        }

        private void Map_Click(object sender, RoutedEventArgs e)
        {
            // 1. Создаем объект окна интерактивной карты
            // Убедитесь, что ваше окно карты называется именно InteractiveMapWindow
            InteractiveMapWindow mapWin = new InteractiveMapWindow();

            // 2. Открываем его
            mapWin.Show();

            // Эту строку можно добавить, если вы хотите закрыть текущее окно выбора
            // this.Close(); 
        }
    }
}
