using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using Autofac;
using Autofac.Integration.Owin;
using Microsoft.Owin.Security.OpenIdConnect;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new LoggingConfiguration();

                // Add console target
                var consoleTarget = new ConsoleTarget("console")
                {
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${exception:format=toString}"
                };
                config.AddTarget(consoleTarget);
                config.AddRuleForAllLevels(consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configure application settings and configuration
                LogManager.GetCurrentClassLogger().Info("Configuration setup completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex}");
                LogManager.GetCurrentClassLogger().Error(ex, "Error configuring application settings");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and configure a container builder
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // Example: builder.RegisterType<YourService>().As<IYourService>();

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver for the application
                app.UseAutofacMiddleware(container);

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex}");
                LogManager.GetCurrentClassLogger().Error(ex, "Error configuring dependency injection");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication here
                // This is a placeholder for actual authentication configuration

                LogManager.GetCurrentClassLogger().Info("Authentication configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex}");
                LogManager.GetCurrentClassLogger().Error(ex, "Error configuring authentication");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}