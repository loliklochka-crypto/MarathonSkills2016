using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace MARATHON_SKILLS_2016
{
    public partial class ImportVolunteersWindow : Window
    {
        public ImportVolunteersWindow()
        {
            InitializeComponent();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv" };
            if (ofd.ShowDialog() == true) txtFilePath.Text = ofd.FileName;
        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilePath.Text)) return;

            try
            {
                var lines = File.ReadAllLines(txtFilePath.Text);
                using (var db = new MarafonSkillsEntities())
                { // Проверь имя своего Entities!
                    foreach (var line in lines.Skip(1))
                    {
                        var d = line.Split(',');
                        // Порядок в CSV: Id, FirstName, LastName, CountryCode, Gender
                        db.Volunteer.Add(new Volunteer
                        {
                            FirstName = d[1].Trim(),
                            LastName = d[2].Trim(),
                            CountryCode = d[3].Trim(),
                            Gender = d[4].Trim()
                        });
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Загрузка завершена успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}