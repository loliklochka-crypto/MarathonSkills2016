using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MARATHON_SKILLS_2016
{
    public partial class SponsorRunnerWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();

        public SponsorRunnerWindow()
        {
            InitializeComponent();
            LoadRunners();
        }

        private void LoadRunners()
        {
            // Мы просто берем список регистраций и вручную склеиваем данные
            var runners = db.Registration.ToList().Select(r => new
            {
                r.RegistrationId,
                // Здесь мы ищем бегуна по его ID вручную
                FullName = db.Runner.FirstOrDefault(run => run.RunnerId == r.RunnerId)?.Email + " [" + r.RegistrationId + "]"
            }).ToList();

            cbRunners.ItemsSource = runners;
        }

        private void cbRunners_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbRunners.SelectedValue != null)
            {
                int regId = (int)cbRunners.SelectedValue;

                // 1. Находим саму регистрацию по ID
                var reg = db.Registration.FirstOrDefault(r => r.RegistrationId == regId);

                if (reg != null)
                {
                    // 2. Берем ID фонда из регистрации и ищем его название в таблице Charity
                    var charity = db.Charity.FirstOrDefault(c => c.CharityId == reg.CharityId);

                    if (charity != null)
                    {
                        lblCharityName.Text = charity.CharityName;
                    }
                }
            }
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtAmount.Text, out int amount))
                txtAmount.Text = (amount + 10).ToString();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtAmount.Text, out int amount) && amount >= 10)
                txtAmount.Text = (amount - 10).ToString();
        }

        private void txtAmount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lblBigAmount != null) lblBigAmount.Text = "$" + txtAmount.Text;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // 1. Создаем объект главного окна
            MainWindow mainWin = new MainWindow();

            // 2. Показываем его
            mainWin.Show();

            // 3. Закрываем текущее окно спонсора
            this.Close();
        }

        private void Pay_Click(object sender, RoutedEventArgs e)
        {
            // 1. Простая валидация
            if (string.IsNullOrEmpty(txtName.Text) || cbRunners.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, заполните имя и выберите бегуна!");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму!");
                return;
            }

            try
            {
                // 2. Создаем запись о спонсорстве
                Sponsorship newSponsorship = new Sponsorship()
                {
                    SponsorName = txtName.Text,
                    RegistrationId = (int)cbRunners.SelectedValue,
                    Amount = amount
                };

                // 3. Сохраняем в базу
                db.Sponsorship.Add(newSponsorship);
                db.SaveChanges();

                MessageBox.Show($"Спасибо! Вы успешно пожертвовали {amount:C0} в фонд {lblCharityName.Text}!");

                // Возвращаемся на главную
                new MainWindow().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}