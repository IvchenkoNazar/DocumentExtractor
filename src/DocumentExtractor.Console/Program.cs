// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Console.Commands;
using DocumentExtractor.Console.UI;
using DocumentExtractor.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace DocumentExtractor.Console;

/// <summary>
/// Main entry point for the Document Extractor console application.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    /// <returns>Exit code.</returns>
    public static async Task<int> Main(string[] args)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File("logs/documentextractor-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        try
        {
            var host = CreateHostBuilder(args).Build();

            // Get the menu and run it
            var menu = host.Services.GetRequiredService<ConsoleMenu>();
            await menu.RunAsync();

            await host.StopAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    /// <summary>
    /// Creates and configures the host builder.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    /// <returns>Configured host builder.</returns>
    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true);
                config.AddUserSecrets<ConsoleMenu>(optional: true);
                config.AddEnvironmentVariables();
            })
            .ConfigureServices((context, services) =>
            {
                // Register infrastructure services
                services.AddExtractionServices(context.Configuration);

                // Register commands
                services.AddTransient<GenerateSchemaCommand>();
                services.AddTransient<ExtractDataCommand>();
                services.AddTransient<ListJobsCommand>();

                // Register UI
                services.AddSingleton<ConsoleMenu>();
            });
}
