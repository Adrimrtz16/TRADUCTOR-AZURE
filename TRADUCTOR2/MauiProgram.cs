using Microsoft.Extensions.Logging;
using TRADUCTOR2.Services;

namespace TRADUCTOR2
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<SpeechService>();
            builder.Services.AddSingleton<TranslatorService>();
            builder.Services.AddSingleton<TextToSpeechService>();

            return builder.Build();
        }
    }
}
