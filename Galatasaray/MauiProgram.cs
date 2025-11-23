using System.IO;
using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;

using Galatasaray.Services;
using Galatasaray.ViewModels;
using Galatasaray.Data;

namespace Galatasaray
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

            // Servicio de sensores
            builder.Services.AddSingleton<ISensorsService, SensorsService>();

            // Base de datos SQLite
            builder.Services.AddSingleton<SensorDatabase>(sp =>
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "sensors.db3");
                return new SensorDatabase(dbPath);
            });

            // ViewModel
            builder.Services.AddSingleton<SensorViewModel>();

            // View
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
