using System;
using System.IO;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace lxsShop.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var contentRoot = File.Exists(Path.Combine(currentDirectory, "appsettings.json"))
                ? currentDirectory
                : AppContext.BaseDirectory;

            return Host.CreateDefaultBuilder(args)
                .UseContentRoot(contentRoot)
                .UseServiceProviderFactory(new AutofacServiceProviderFactory())
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
        }
    }
}
