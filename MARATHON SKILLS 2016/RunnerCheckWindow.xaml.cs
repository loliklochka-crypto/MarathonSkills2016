using System;
using System.Windows;
using System.Windows.Threading;


namespace MARATHON_SKILLS_2016
{
    public partial class RunnerCheckWindow : Window
    {
        DateTime startTime = new DateTime(2026, 09, 05, 06, 00, 00);
        DispatcherTimer timer = new DispatcherTimer();

        public RunnerCheckWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => {
                TimeSpan t = startTime - DateTime.Now;
                lblTimer.Text = $"{t.Days} дней {t.Hours} часов и {t.Minutes} минут до старта марафона!";
            };
            timer.Start();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void NewRunner_Click(object sender, RoutedEventArgs e)
        {
            RegisterRunnerWindow regWin = new RegisterRunnerWindow();
            regWin.Show();
            this.Close();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWin = new LoginWindow();
            loginWin.Show();
            this.Close();
        }
    }
}