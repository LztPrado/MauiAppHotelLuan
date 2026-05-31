using Microsoft.Extensions.Logging;

namespace MauiAppHotelLuan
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
                    fonts.AddFont("RobotoMono-Regular.ttf", "RobotoMonoRegular");
                    fonts.AddFont("RobotoMono-Light.ttf", "RobotoMonoLight");
                    fonts.AddFont("RobotoMono-SemiBold.ttf", "RobotoMonoSemiBold");
                    fonts.AddFont("RobotoMono-Bold.ttf", "RobotoMonoBold");

                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
