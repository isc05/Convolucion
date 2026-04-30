using Microsoft.Extensions.Logging;
using Convolucion.Services;
using Convolucion.ViewModels;
using Convolucion.Views;

namespace Convolucion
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
                    fonts.AddFont("MaterialSymbolsRounded.ttf", "MaterialIcons");
                });
            // Registro de Servicios (Capa de lógica de negocio)
            // Usamos Singleton para el servicio matemático ya que no guarda estado y es costoso de instanciar repetidamente
            builder.Services.AddSingleton<IStatisticsService, StatisticsService>();

            // Registro de ViewModels y Views (Capa de presentación)
            // Usamos Transient para que se genere una instancia limpia cada vez que se navega a la página, previniendo corrupción de estado
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
