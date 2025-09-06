
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Data.Entity;

namespace Bookstore
{
    // Custom DbConfiguration class for Entity Framework 6
    public class BookstoreDbConfiguration : DbConfiguration
    {
        public BookstoreDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", System.Data.Entity.SqlServer.SqlProviderServices.Instance);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Add connection string
            var connectionString = builder.Configuration["ConnectionStrings:BookstoreDatabaseConnection"]
                ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

            // Add app settings
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Register areas
            builder.Services.AddMvc()
                .AddNewtonsoftJson();

            // Configure bundling and minification
            // Note: In ASP.NET Core, use WebOptimizer or other bundling solutions
            // builder.Services.AddWebOptimizer(); // Uncomment if WebOptimizer package is added

            // Add logging
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Entity Framework 6 will automatically discover the DbConfiguration class
            // No need to explicitly set configuration here

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Global error handling
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; } = "Development";
        public ServiceSettings Services { get; set; } = new ServiceSettings();
        public AuthenticationSettings Authentication { get; set; } = new AuthenticationSettings();
        public FileSettings Files { get; set; } = new FileSettings();
    }

    public class ServiceSettings
    {
        public string Authentication { get; set; } = "local";
        public string Database { get; set; } = "local";
        public string FileService { get; set; } = "local";
        public string ImageValidationService { get; set; } = "local";
        public string LoggingService { get; set; } = "local";
    }

    public class AuthenticationSettings
    {
        public CognitoSettings Cognito { get; set; } = new CognitoSettings();
    }

    public class CognitoSettings
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FileSettings
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}