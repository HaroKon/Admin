using Append.Blazor.Printing;
using Blazored.LocalStorage;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using VotingAdminSide.Class;

namespace VotingAdminSide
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

            builder.Services.AddScoped(sp =>
                  new HttpClient
                  {
                      BaseAddress = new Uri(builder.Configuration["FrontendUrl"] ?? "https://localhost:7224")//https://localhost:7224
                  });

            builder.Services.AddScoped<GlobalClass>();

            builder.Services.AddBlazoredLocalStorage();

            builder.Services.AddMudServices();
            builder.Services.AddAntDesign();

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddScoped<IPrintingService, PrintingService>();
#if DEBUG

            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
