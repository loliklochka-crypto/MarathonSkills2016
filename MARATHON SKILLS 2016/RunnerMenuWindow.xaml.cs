using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace MARATHON_SKILLS_2016
{
    public partial class RunnerMenuWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();
        DispatcherTimer timer = new DispatcherTimer();

        public RunnerMenuWindow()
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => {
                if (lblTimer != null) lblTimer.Text = TimerClass.GetTime();
            };
            timer.Start();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void RegMarathon_Click(object sender, RoutedEventArgs e) => MessageBox.Show("В разработке");
        private void EditProfile_Click(object sender, RoutedEventArgs e) => new EditProfileWindow().Show();
        private void MySponsor_Click(object sender, RoutedEventArgs e) => new MySponsorWindow().Show();
        private void Contacts_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Контакты: +55 11 9988 7766");

        private void MyResults_Click(object sender, RoutedEventArgs e)
        {
            MyResultsWindow resultsWin = new MyResultsWindow();
            resultsWin.Show();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр окна регистрации на марафон
            MarathonRegistrationWindow regWindow = new MarathonRegistrationWindow();
            regWindow.Show();
            this.Close(); // Закрываем меню, чтобы не висело на заднем фоне
        }
    }
}