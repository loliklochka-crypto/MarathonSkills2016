using System;
using System.Windows;
using System.Windows.Threading;

namespace MARATHON_SKILLS_2016
{
    public partial class MainWindow : Window
    {
        DateTime startTime = new DateTime(2026, 09, 05, 06, 00, 00);
        DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan t = startTime - DateTime.Now;
            if (lblTimer != null)
                lblTimer.Text = $"{t.Days} дней {t.Hours} часов и {t.Minutes} минут до старта марафона!";
        }

        // ПРОВЕРЬ ЭТО ИМЯ
        private void RunnerButton_Click(object sender, RoutedEventArgs e)
        {
            RunnerCheckWindow checkWin = new RunnerCheckWindow();
            checkWin.Show();
            this.Close();
        }

        // ПРОВЕРЬ ЭТО ИМЯ (если есть в XAML)
        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }

        private void BeRunner_Click(object sender, RoutedEventArgs e)
        {
            // Это сработает при нажатии на "Я хочу стать бегуном"
            RunnerCheckWindow checkWin = new RunnerCheckWindow();
            checkWin.Show();
            this.Close();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWin = new LoginWindow();
            loginWin.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // 1. Создаем объект (экземпляр) окна
            SponsorRunnerWindow sponsorWin = new SponsorRunnerWindow();

            // 2. Показываем его на экране
            sponsorWin.Show();

            // 3. Закрываем текущее окно (если нужно, чтобы меню исчезло)
            this.Close();
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            new AboutMarathonWindow().Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            AboutMarathonWindow infoWin = new AboutMarathonWindow();
            infoWin.Show();
            // this.Close(); // Раскомментируй, если хочешь, чтобы главное меню закрывалось
        }

        private void TestCoord_Click(object sender, RoutedEventArgs e)
        {
            CoordinatorMenuWindow win = new CoordinatorMenuWindow();
            win.Show();
            this.Close();
        }


        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Это окно должно быть создано в проекте (LoginWindow.xaml)
            LoginWindow loginWin = new LoginWindow();
            loginWin.Show();
            this.Close();
        }
    }
}