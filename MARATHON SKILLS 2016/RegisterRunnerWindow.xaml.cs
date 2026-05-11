using System;
using System.Linq; // Добавилось для работы со списками .ToList()
using System.Windows;

namespace MARATHON_SKILLS_2016
{
    public partial class RegisterRunnerWindow : Window
    {
        // 1. Создаем "мост" к базе данных
        MarafonSkillsEntities db = new MarafonSkillsEntities();

        public RegisterRunnerWindow()
        {
            InitializeComponent();

            // 2. Вызываем загрузку данных при открытии окна
            LoadDataToComboBox();
        }

        // 3. Метод, который наполняет списки
        private void LoadDataToComboBox()
        {
            try
            {
                // Заполняем страны
                cbCountry.ItemsSource = db.Country.ToList();
                cbCountry.DisplayMemberPath = "CountryName";
                cbCountry.SelectedValuePath = "CountryCode";

                // Заполняем пол
                cbGender.ItemsSource = db.Gender.ToList();
                cbGender.DisplayMemberPath = "Gender1";
                cbGender.SelectedValuePath = "Gender1";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка базы: " + ex.Message);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            RunnerCheckWindow win = new RunnerCheckWindow();
            win.Show();
            this.Close();
        }

        private void BrowsePhoto_Click(object sender, RoutedEventArgs e)
        {
            // Логика выбора фото будет здесь позже
        }
        private void Registration_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка на пустые поля (базовая валидация по ТЗ)
            if (string.IsNullOrWhiteSpace(tbEmail.Text) || string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                MessageBox.Show("Email и пароль обязательны для заполнения!");
                return;
            }

            // 2. Проверка совпадения паролей
            if (pbPassword.Password != pbConfirmPassword.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            try
            {
                // 3. Создаем запись в таблице User
                User newUser = new User()
                {
                    Email = tbEmail.Text,
                    Password = pbPassword.Password,
                    FirstName = tbFirstName.Text,
                    LastName = tbLastName.Text,
                    RoleId = "R" // Роль Runner
                };
                db.User.Add(newUser);

                // 4. Создаем запись в таблице Runner
                Runner newRunner = new Runner()
                {
                    Email = tbEmail.Text,
                    Gender = cbGender.SelectedValue.ToString(),
                    CountryCode = cbCountry.SelectedValue.ToString(),
                    // Если в базе есть поле для даты рождения, добавь его здесь, 
                    // иначе будет ошибка при сохранении
                };
                db.Runner.Add(newRunner);

                // 5. Сохраняем в базу
                db.SaveChanges();

                MessageBox.Show("Вы успешно зарегистрированы в системе!");

                // --- ПЕРЕХОД НА НОВОЕ ОКНО ---
                // Создаем окно регистрации на марафон (Сессия 2, пункт 5)
                MarathonRegistrationWindow marathonWin = new MarathonRegistrationWindow();
                marathonWin.Show();

                // Закрываем текущее окно регистрации бегуна
                this.Close();
            }
            catch (Exception ex)
            {
                // Если вылетает ошибка "Inner Exception", значит в базе есть обязательные поля, которые мы не заполнили
                MessageBox.Show("Ошибка при сохранении: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }
    }
}