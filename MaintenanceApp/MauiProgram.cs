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

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
