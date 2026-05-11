using System;
using System.Linq;
using System.Windows;

namespace MARATHON_SKILLS_2016
{
    public partial class LoginWindow : Window
    {
        // Контекст базы данных
        MarafonSkillsEntities db = new MarafonSkillsEntities();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка на пустые поля
            if (string.IsNullOrEmpty(tbEmail.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                MessageBox.Show("Введите Email и Пароль!");
                return;
            }

            try
            {
                string email = tbEmail.Text;
                string pass = pbPassword.Password; // Используем имя из твоего XAML

                // 2. Поиск пользователя
                var user = db.User.FirstOrDefault(u => u.Email == email && u.Password == pass);

                if (user != null)
                {
                    // 3. Переход по ролям
                    if (user.RoleId == "C") // Координатор
                    {
                        CoordinatorMenuWindow coordMenu = new CoordinatorMenuWindow();
                        coordMenu.Show();
                        this.Close();
                    }
                    else if (user.RoleId == "R") // Бегун
                    {
                        RunnerMenuWindow runnerMenu = new RunnerMenuWindow();
                        runnerMenu.Show();
                        this.Close();
                    }
                    else if (user.RoleId == "A") // Администратор
                    {
                        MessageBox.Show("Меню администратора в разработке");
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}