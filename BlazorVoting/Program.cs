using BlazorVoting.Class;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

namespace BlazorVoting
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped<GlobalClass>();

            builder.Services.AddMudServices();
            builder.Services.AddAntDesign();


            builder.Services.AddScoped(sp =>
               new HttpClient
               {
                   BaseAddress = new Uri(builder.Configuration["FrontendUrl"] ?? "https://localhost:7224")//https://localhost:7224
               });

            //builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
