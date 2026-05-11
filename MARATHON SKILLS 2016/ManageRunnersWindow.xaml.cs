using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace MARATHON_SKILLS_2016
{
    public partial class ManageRunnersWindow : Window
    {
        public ManageRunnersWindow()
        {
            InitializeComponent();
            LoadData(); // Загружаем данные при открытии
        }

        // Метод для загрузки и объединения данных из таблиц
        private void LoadData()
        {
            try
            {
                // ЗАМЕНИ MarathonSkillsEntities на имя своей модели из EDMX!
                using (var db = new MarafonSkillsEntities())
                {
                    var runners = (from reg in db.Registration
                                   join run in db.Runner on reg.RunnerId equals run.RunnerId
                                   join usr in db.User on run.Email equals usr.Email
                                   join stat in db.RegistrationStatus on reg.RegistrationStatusId equals stat.RegistrationStatusId
                                   select new RunnerView
                                   {
                                       FirstName = usr.FirstName,
                                       LastName = usr.LastName,
                                       Email = usr.Email,
                                       StatusName = stat.RegistrationStatus1,
                                       Gender = run.Gender,
                                       Country = run.CountryCode
                                   }).ToList();

                    dgRunners.ItemsSource = runners;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        // Кнопка ОБНОВИТЬ (если ты добавил её в XAML)
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void ExportCSV_Click(object sender, RoutedEventArgs e)
        {
            if (dgRunners.ItemsSource == null) return;

            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = "RunnersReport.csv"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    // Используем UTF-8 с BOM, чтобы Excel понимал кириллицу
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("Имя;Фамилия;Email;Статус;Пол;Страна");

                        foreach (RunnerView r in dgRunners.ItemsSource)
                        {
                            sw.WriteLine($"{r.FirstName};{r.LastName};{r.Email};{r.StatusName};{r.Gender};{r.Country}");
                        }
                    }
                    MessageBox.Show("Данные успешно выгружены в CSV!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                }
            }
        }

        private void EmailList_Click(object sender, RoutedEventArgs e)
        {
            if (dgRunners.ItemsSource == null) return;

            StringBuilder sb = new StringBuilder();
            foreach (RunnerView r in dgRunners.ItemsSource)
            {
                // Формат по заданию: "Фамилия Имя" <email>;
                sb.Append($"\"{r.LastName} {r.FirstName}\" <{r.Email}>; ");
            }

            // Выводим список в окно сообщения для копирования
            if (sb.Length > 0)
                MessageBox.Show(sb.ToString(), "Список E-mail");
            else
                MessageBox.Show("Список пуст");
        }

        // Код кнопки "Назад" в ManageRunnersWindow.xaml.cs
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            CoordinatorMenuWindow win = new CoordinatorMenuWindow();
            win.Show();
            this.Close();
        }
    }

    public class RunnerView
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string StatusName { get; set; }
        public string Gender { get; set; }
        public string Country { get; set; }
    }
}