using Microsoft.Extensions.Logging;
using KpssApp.Services;
using KpssApp.ViewModels;
using KpssApp.Views;

namespace KpssApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ---- Services (DI) ----
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<IPomodoroService, PomodoroService>();
            // Faz 2: RoutineService
            // Faz 3: SpacedRepetitionService
            // Faz 4: FlashcardService, NotificationService

            // ---- ViewModels ----
            builder.Services.AddSingleton<PomodoroViewModel>();
            builder.Services.AddTransient<ForestViewModel>();

            // ---- Views (Pages) ----
            builder.Services.AddTransient<PomodoroPage>();
            builder.Services.AddTransient<ForestPage>();
            builder.Services.AddTransient<RoutinePage>();
            builder.Services.AddTransient<MistakeBoxPage>();
            builder.Services.AddTransient<FlashcardPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}