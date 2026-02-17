using Microsoft.Extensions.Logging;
using WordEditor.Data;
using WordEditor.ViewModels;
using WordEditor.Views;

namespace WordEditor
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            SQLitePCL.Batteries_V2.Init();
            
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<DatabaseService>();
            
            builder.Services.AddSingleton<DocumentListViewModel>();
            builder.Services.AddTransient<EditorViewModel>();
            
            builder.Services.AddSingleton<DocumentListPage>();
            builder.Services.AddSingleton<EditorPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
