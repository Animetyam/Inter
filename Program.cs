using Microsoft.AspNetCore.Hosting;
using Serilog.AspNetCore;
using Serilog;
using Serilog.Sinks.MongoDB;
using Serilog.Settings.Configuration;

namespace Inter
{

    public class Program
    {

        public static Config CurrentConfig = new Config();

        public static ApiConfig CurrentSearchConf = new ApiConfig ();

        public static async Task Main(string[] args)
        {
            await Mongo.CheckConfig();

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddHostedService<Worker>();
            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller}/{action}");
            app.Run();

        }
    }
}