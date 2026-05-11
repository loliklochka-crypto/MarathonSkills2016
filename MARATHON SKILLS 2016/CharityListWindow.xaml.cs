using System;
using System.Linq;
using System.Windows;

namespace MARATHON_SKILLS_2016
{
    public partial class CharityListWindow : Window
    {
        // Используем имя из твоего App.config
        MarafonSkillsEntities db = new MarafonSkillsEntities();

        public CharityListWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Проверяем соединение и загружаем список организаций
                var charities = db.Charity.ToList();
                dgCharities.ItemsSource = charities;
            }
            catch (Exception ex)
            {
                // Если база не подцепилась, выведем понятную ошибку
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
            }
        }
    }
}