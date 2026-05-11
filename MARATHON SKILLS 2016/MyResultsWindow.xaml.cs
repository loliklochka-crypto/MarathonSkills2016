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
    /// Логика взаимодействия для MyResultsWindow.xaml
    /// </summary>
    public partial class MyResultsWindow : Window
    {
        MarafonSkillsEntities db = new MarafonSkillsEntities();
        string userEmail = "Romanbatyrgaree@gmail.com"; // Позже заменим на динамический

        public MyResultsWindow()
        {
            InitializeComponent();
            LoadResults();
        }

        private void LoadResults()
        {
            // 1. Находим текущего бегуна
            var runner = db.Runner.FirstOrDefault(r => r.Email == userEmail);
            if (runner == null) return;

            // 2. Делаем Join всех таблиц вручную
            var query = from reg in db.Registration
                        join re in db.RegistrationEvent on reg.RegistrationId equals re.RegistrationId
                        join ev in db.Event on re.EventId equals ev.EventId
                        join mar in db.Marathon on ev.MarathonId equals mar.MarathonId
                        join et in db.EventType on ev.EventTypeId equals et.EventTypeId
                        where reg.RunnerId == runner.RunnerId
                        select new
                        {
                            MarathonName = mar.MarathonName,
                            EventTypeName = et.EventTypeName,
                            RaceTime = re.RaceTime
                        };

            // 3. Выполняем запрос и форматируем время в памяти (C#)
            var results = query.AsEnumerable().Select(r => new
            {
                EventName = r.MarathonName,
                DistanceName = r.EventTypeName,
                TimeFormatted = r.RaceTime.HasValue && r.RaceTime > 0
                    ? TimeSpan.FromSeconds((double)r.RaceTime.Value).ToString(@"hh\:mm\:ss")
                    : "N/A",
                Place = "—" // Место обычно высчитывается отдельно, пока оставим заглушку
            }).ToList();

            // 4. Привязываем к таблице
            dgResults.ItemsSource = results;

            if (results.Count == 0)
            {
                MessageBox.Show("Данные в таблице RegistrationEvent не найдены для вашего RunnerId. Проверьте SQL базу.");
            }
        }

        private void ForceAddResult()
        {
            var runner = db.Runner.FirstOrDefault(r => r.Email == userEmail);
            if (runner != null)
            {
                // Находим регистрацию
                var reg = db.Registration.FirstOrDefault(r => r.RunnerId == runner.RunnerId);
                // Находим любое событие
                var ev = db.Event.FirstOrDefault();

                if (reg != null && ev != null)
                {
                    // Проверяем, нет ли уже такого результата
                    var existing = db.RegistrationEvent.FirstOrDefault(re => re.RegistrationId == reg.RegistrationId);

                    if (existing == null)
                    {
                        // СОЗДАЕМ РЕЗУЛЬТАТ ВРУЧНУЮ
                        var newResult = new RegistrationEvent()
                        {
                            RegistrationId = reg.RegistrationId,
                            EventId = ev.EventId,
                            BibNumber = 555,
                            RaceTime = 12450 // 3.5 часа
                        };

                        db.RegistrationEvent.Add(newResult);
                        db.SaveChanges(); // Сохраняем в базу!
                        MessageBox.Show("Результат успешно создан в базе!");
                    }
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void dgResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
