using KpssApp.Views;

namespace KpssApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Sekmede olmayan, Pomodoro'dan push ile açılan sayfaların route kayıtları:
            Routing.RegisterRoute("ForestPage", typeof(ForestPage));
        }
    }
}