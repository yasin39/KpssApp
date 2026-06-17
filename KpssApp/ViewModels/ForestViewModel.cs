using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using KpssApp.Services;

namespace KpssApp.ViewModels
{
    /// <summary>
    /// "Orman" istatistik ekranının ViewModel'i. Ham odak oturumu ve ağaç
    /// kayıtlarını okuyup, ekranda gösterilecek günlük ve son 7 günlük özetlere dönüştürür.
    /// </summary>
    public partial class ForestViewModel : BaseViewModel
    {
        private readonly IPomodoroService _pomodoroService;

        [ObservableProperty]
        private int todayMinutes;

        [ObservableProperty]
        private int todayTrees;

        [ObservableProperty]
        private int weekMinutes;

        [ObservableProperty]
        private int weekTrees;

        [ObservableProperty]
        private int totalTrees;

        /// <summary>
        /// Bar grafiğe verilecek son 7 günün günlük dakikaları; indeks 0 en eski, indeks 6 bugün.
        /// Binding desteklemeyen <see cref="Microsoft.Maui.Graphics.IDrawable"/> tarafından okunur.
        /// </summary>
        public int[] WeeklyMinutes { get; private set; } = new int[7];

        /// <summary>Bar grafiğin gün etiketleri; <see cref="WeeklyMinutes"/> ile aynı sırada.</summary>
        public string[] WeeklyLabels { get; private set; } = new string[7];

        /// <summary>Ağaç ızgarasına bağlanan ikon listesi: her dikilmiş ağaç için bir öğe.</summary>
        public ObservableCollection<string> TreeIcons { get; } = new ObservableCollection<string>();

        public ForestViewModel(IPomodoroService pomodoroService)
        {
            _pomodoroService = pomodoroService;
        }

        /// <summary>
        /// Veritabanından tüm oturum ve ağaçları çekip özet istatistikleri, günlük dökümü
        /// ve ağaç ızgarasını hesaplar. Sayfa her görünür olduğunda çağrılır.
        /// </summary>
        /// <remarks>
        /// Gruplama yerel güne göre yapılır: UTC saklanan tarihler önce yerele çevrilir.
        /// "Hafta" takvim haftası değil, bugünü de kapsayan son 7 gündür (kayan pencere).
        /// </remarks>
        public async Task LoadAsync()
        {
            var sessions = await _pomodoroService.GetAllSessionsAsync();
            var trees = await _pomodoroService.GetAllTreesAsync();

            var today = DateTime.Now.Date;
            var weekStart = today.AddDays(-6);

            // Son 7 günün her biri için dakika kovalarını hazırla (indeks 0 = 6 gün önce).
            var dailySeconds = new int[7];

            for (int i = 0; i < 7; i++)
            {
                var day = weekStart.AddDays(i);
                WeeklyLabels[i] = GetDayAbbreviation(day.DayOfWeek);
            }

            int todaySeconds = 0;
            int weekSeconds = 0;

            foreach (var session in sessions)
            {
                var localDate = session.StartTimeUtc.ToLocalTime().Date;

                if (localDate == today)
                {
                    todaySeconds += session.ActualSeconds;
                }

                if (localDate >= weekStart && localDate <= today)
                {
                    weekSeconds += session.ActualSeconds;

                    int index = (localDate - weekStart).Days;
                    dailySeconds[index] += session.ActualSeconds;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                WeeklyMinutes[i] = dailySeconds[i] / 60;
            }

            int todayTreeCount = 0;
            int weekTreeCount = 0;

            foreach (var tree in trees)
            {
                var localDate = tree.PlantedAtUtc.ToLocalTime().Date;

                if (localDate == today)
                {
                    todayTreeCount++;
                }

                if (localDate >= weekStart && localDate <= today)
                {
                    weekTreeCount++;
                }
            }

            TodayMinutes = todaySeconds / 60;
            WeekMinutes = weekSeconds / 60;
            TodayTrees = todayTreeCount;
            WeekTrees = weekTreeCount;
            TotalTrees = trees.Count;

            TreeIcons.Clear();
            foreach (var tree in trees)
            {
                TreeIcons.Add("🌳");
            }
        }

        /// <summary>
        /// Gün adının Türkçe iki/üç harfli kısaltmasını döndürür (bar grafik etiketleri için).
        /// Cihaz dil ayarından bağımsız tutarlı etiket sağlamak amacıyla elle eşlenmiştir.
        /// </summary>
        private string GetDayAbbreviation(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday:
                    return "Pzt";
                case DayOfWeek.Tuesday:
                    return "Sal";
                case DayOfWeek.Wednesday:
                    return "Çar";
                case DayOfWeek.Thursday:
                    return "Per";
                case DayOfWeek.Friday:
                    return "Cum";
                case DayOfWeek.Saturday:
                    return "Cmt";
                default:
                    return "Paz";
            }
        }
    }
}