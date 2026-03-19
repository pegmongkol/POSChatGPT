using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using POSChatGPT.Services;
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

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<SeedDataService>();
            builder.Services.AddSingleton<ImageStorageService>();
            builder.Services.AddSingleton<ReceiptHtmlBuilder>();
            builder.Services.AddSingleton<IReceiptPrinterService, ReceiptPrinterService>();

            builder.Services.AddTransient<PosDesignerViewModel>();
            builder.Services.AddTransient<MenuItemEditorViewModel>();

            builder.Services.AddTransient<PosDesignerPage>();
            builder.Services.AddTransient<MenuItemEditorPage>();

            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<App>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
