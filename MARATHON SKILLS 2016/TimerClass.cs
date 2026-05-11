using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MARATHON_SKILLS_2016
{
    public static class TimerClass
    {
        public static string GetTime()
        {
            DateTime eventDate = new DateTime(2026, 09, 05, 06, 00, 00); // Дата марафона
            TimeSpan t = eventDate - DateTime.Now;

            if (t.Ticks < 0) return "Марафон уже начался!";

            return $"{t.Days} дней {t.Hours} часов {t.Minutes} минут и {t.Seconds} секунд до старта марафона!";
        }
    }
}
