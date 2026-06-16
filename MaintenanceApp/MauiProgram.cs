using MaintenanceApp.Services;
using Microsoft.Extensions.Logging;
using Radzen;

namespace MaintenanceApp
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
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddRadzenComponents();
            builder.Services.AddSingleton<DeviceService>();
            builder.Services.AddSingleton<QrService>();
            builder.Services.AddSingleton<DataService>();
            builder.Services.AddSingleton<AppSettingsService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<MaintenanceService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // ========== ИНИЦИАЛИЗАЦИЯ БД (синхронная) ==========
            using (var scope = app.Services.CreateScope())
            {
                var dataService = scope.ServiceProvider.GetRequiredService<DataService>();
                dataService.EnsureDatabaseCreated();  // ← синхронный метод
            }
            // =====================================================

            return app;

        }
    }
}
