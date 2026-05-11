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
    /// Логика взаимодействия для MySponsorWindow.xaml
    /// </summary>
    public partial class MySponsorWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();
        string userEmail = "Romanbatyrgaree@gmail.com"; // Тестовый email

        public MySponsorWindow()
        {
            InitializeComponent();
            LoadSponsors();
        }

        private void LoadSponsors()
        {
            // 1. Находим бегуна
            var currentRunner = db.Runner.FirstOrDefault(r => r.Email == userEmail);

            if (currentRunner != null)
            {
                // 2. Находим регистрацию
                var registration = db.Registration.FirstOrDefault(r => r.RunnerId == currentRunner.RunnerId);

                if (registration != null)
                {
                    // 3. Находим фонд напрямую через таблицу Charity по ID из регистрации
                    var charityId = registration.CharityId;
                    var charity = db.Charity.FirstOrDefault(c => c.CharityId == charityId);

                    lblCharityName.Text = charity != null ? charity.CharityName : "Фонд не найден";

                    // 4. Берем спонсоров
                    var sponsors = db.Sponsorship.Where(s => s.RegistrationId == registration.RegistrationId).ToList();

                    dgSponsors.ItemsSource = sponsors;

                    // 5. Сумма
                    decimal total = sponsors.Sum(s => s.Amount);
                    lblTotal.Text = $"Всего: {total:C}";
                }
                else
                {
                    lblCharityName.Text = "Регистрация на марафон не найдена";
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void dgSponsors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
