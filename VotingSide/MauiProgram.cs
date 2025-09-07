using Microsoft.Extensions.Logging;

namespace VotingSide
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

            builder.Services.AddAntDesign();

            //https://localhost:7224
            builder.Services.AddScoped(sp =>
           new HttpClient
           {
               BaseAddress = new Uri(builder.Configuration["FrontendUrl"] ?? "https://localhost:7224")//https://localhost:7224
           });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
