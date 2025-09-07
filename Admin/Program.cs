
using Admin.Class;
using Admin.Hubs;
using Admin.Services;

namespace Admin
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddTransient<AppDb>();
            builder.Services.AddTransient<VotingSystemServices>();
            builder.Services.AddTransient<CategoryServices>();
            builder.Services.AddTransient<CandidateServices>();
            builder.Services.AddTransient<VoterServices>();
            builder.Services.AddTransient<WeatherForecast>();

            builder.Services.AddSignalR();

            builder.Services.AddHttpClient();

            builder.Services.AddCors(options =>
            {

                options.AddDefaultPolicy(

                    policy =>
                    {
                        policy.AllowAnyOrigin()
                        .WithMethods("GET", "POST")
                        .AllowAnyHeader();
                    });
            });



            var app = builder.Build();


            // Enable CORS globally
            //app.UseCors("AllowAll");

            //Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.MapHub<CallingHub>("/callinghub");

            app.Run();
        }
    }
}
