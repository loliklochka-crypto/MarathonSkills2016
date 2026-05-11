using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MARATHON_SKILLS_2016
{
    public partial class MarathonRegistrationWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();

        public MarathonRegistrationWindow()
        {
            InitializeComponent();
            cbCharity.ItemsSource = db.Charity.ToList();
        }

        private void Recalculate(object sender, RoutedEventArgs e)
        {
            if (lblTotalCost == null) return;

            int total = 0;

            // Дистанции
            if (chFull.IsChecked == true) total += 145;
            if (chHalf.IsChecked == true) total += 75;
            if (chSmall.IsChecked == true) total += 20;

            // Комплекты
            if (rbB.IsChecked == true) total += 20;
            if (rbC.IsChecked == true) total += 45;

            // Сумма спонсорства (валидация)
            int charityAmount = 0;
            if (int.TryParse(tbCharityAmount.Text, out charityAmount))
            {
                total += charityAmount;
            }

            lblTotalCost.Text = "$" + total.ToString();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Или переход на меню
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var runner = db.Runner.FirstOrDefault(r => r.Email == "Romanbatyrgaree@gmail.com");
                if (runner == null) { MessageBox.Show("Бегун не найден"); return; }
                if (cbCharity.SelectedItem == null) { MessageBox.Show("Выберите фонд!"); return; }

                // 1. Создаем основную регистрацию
                Registration newReg = new Registration()
                {
                    RunnerId = runner.RunnerId,
                    RegistrationDateTime = DateTime.Now,
                    RaceKitOptionId = rbA.IsChecked == true ? "A" : (rbB.IsChecked == true ? "B" : "C"),
                    RegistrationStatusId = 1,
                    Cost = decimal.Parse(lblTotalCost.Text.Replace("$", "")),
                    CharityId = (int)cbCharity.SelectedValue,
                    SponsorshipTarget = decimal.Parse(tbCharityAmount.Text)
                };

                db.Registration.Add(newReg);
                db.SaveChanges(); // Сохраняем, чтобы получить RegistrationId

                // 2. СВЯЗЫВАЕМ С ДИСТАНЦИЯМИ (RegistrationEvent)
                // ВАЖНО: Коды '16_6FM', '16_6HM', '16_6FR' должны быть в твоей таблице Event
                if (chFull.IsChecked == true) AddEvent(newReg.RegistrationId, "16_6FM");
                if (chHalf.IsChecked == true) AddEvent(newReg.RegistrationId, "16_6HM");
                if (chSmall.IsChecked == true) AddEvent(newReg.RegistrationId, "16_6FR");

                db.SaveChanges();

                MessageBox.Show("Вы успешно зарегистрированы!");
                new RegistrationConfirmationWin().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Вспомогательный метод для добавления дистанции
        private void AddEvent(int regId, string eventId)
        {
            var ev = new RegistrationEvent()
            {
                RegistrationId = regId,
                EventId = eventId,
                BibNumber = 0 // Номер присвоится позже администратором
            };
            db.RegistrationEvent.Add(ev);
        }
    }
}