using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using POSChatGPT.ViewModels;
using POSChatGPT.Views;

namespace POSChatGPT
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<PosDesignerViewModel>();
            builder.Services.AddSingleton<PosDesignerPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
