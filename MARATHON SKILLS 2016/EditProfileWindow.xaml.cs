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
    /// Логика взаимодействия для EditProfileWindow.xaml
    /// </summary>
    public partial class EditProfileWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();
        string userEmail = "Romanbatyrgaree@gmail.com"; // Временно для теста

        public EditProfileWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Заполняем комбобоксы (как в регистрации)
            cbCountry.ItemsSource = db.Country.ToList();
            cbCountry.DisplayMemberPath = "CountryName";
            cbCountry.SelectedValuePath = "CountryCode";

            cbGender.ItemsSource = db.Gender.ToList();
            cbGender.DisplayMemberPath = "Gender1";
            cbGender.SelectedValuePath = "Gender1";

            // Загружаем данные пользователя из базы
            var user = db.User.FirstOrDefault(u => u.Email == userEmail);
            var runner = db.Runner.FirstOrDefault(r => r.Email == userEmail);

            if (user != null)
            {
                lblEmail.Text = user.Email;
                tbFirstName.Text = user.FirstName;
                tbLastName.Text = user.LastName;
                pbPassword.Password = user.Password;
                pbConfirmPassword.Password = user.Password;

                if (runner != null)
                {
                    cbGender.SelectedValue = runner.Gender;
                    cbCountry.SelectedValue = runner.CountryCode;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Находим пользователя и бегуна в базе по Email
                var user = db.User.FirstOrDefault(u => u.Email == userEmail);
                var runner = db.Runner.FirstOrDefault(r => r.Email == userEmail);

                if (user != null && runner != null)
                {
                    // 2. Валидация паролей (если решили сменить)
                    if (!string.IsNullOrWhiteSpace(pbPassword.Password))
                    {
                        if (pbPassword.Password != pbConfirmPassword.Password)
                        {
                            MessageBox.Show("Пароли не совпадают!");
                            return;
                        }
                        user.Password = pbPassword.Password;
                    }

                    // 3. Обновляем данные пользователя
                    user.FirstName = tbFirstName.Text;
                    user.LastName = tbLastName.Text;

                    // 4. Обновляем данные бегуна
                    runner.Gender = cbGender.SelectedValue.ToString();
                    runner.CountryCode = cbCountry.SelectedValue.ToString();

                    // 5. Сохраняем изменения в БД физически
                    db.SaveChanges();

                    MessageBox.Show("Данные успешно обновлены!");
                    this.Close(); // Возвращаемся в меню
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

            private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            // Просто закрываем текущее окно и возвращаемся в меню
            this.Close();
        }
    }
    }

