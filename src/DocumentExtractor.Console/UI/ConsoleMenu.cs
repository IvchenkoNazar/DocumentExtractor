// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Console.Commands;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace DocumentExtractor.Console.UI;

/// <summary>
/// Main console menu for the application.
/// </summary>
internal class ConsoleMenu
{
    private readonly IServiceProvider serviceProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsoleMenu"/> class.
    /// </summary>
    /// <param name="serviceProvider">Service provider for dependency injection.</param>
    public ConsoleMenu(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <summary>
    /// Runs the main menu loop.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        DisplayBanner();

        while (!cancellationToken.IsCancellationRequested)
        {
            AnsiConsole.WriteLine();
            var choice = await AnsiConsole.PromptAsync(
                new SelectionPrompt<string>()
                    .Title("[bold blue]What would you like to do?[/]")
                    .PageSize(10)
                    .AddChoices(
                        "📄 Generate Schema from Document",
                        "🔍 Extract Data with Schema",
                        "📋 View Job History",
                        "⚙️  Configure Settings",
                        "❌ Exit"),
                cancellationToken);

            AnsiConsole.WriteLine();

            try
            {
                switch (choice)
                {
                    case "📄 Generate Schema from Document":
                        await this.GenerateSchemaAsync(cancellationToken);
                        break;

                    case "🔍 Extract Data with Schema":
                        await this.ExtractDataAsync(cancellationToken);
                        break;

                    case "📋 View Job History":
                        await this.ListJobsAsync(cancellationToken);
                        break;

                    case "⚙️  Configure Settings":
                        ConfigureSettings();
                        break;

                    case "❌ Exit":
                        AnsiConsole.MarkupLine("[yellow]Goodbye![/]");
                        return;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex);
            }

            WaitForContinue();
        }
    }

    private static void DisplayBanner()
    {
        AnsiConsole.Clear();

        var banner = new FigletText("Document Extractor")
            .LeftJustified()
            .Color(Color.Blue);

        AnsiConsole.Write(banner);
        AnsiConsole.WriteLine();

        var panel = new Panel("[bold]AI-Powered Document Data Extraction[/]\n[grey]Built with .NET 10.0 & Clean Architecture[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Blue)
            .Padding(1, 0);

        AnsiConsole.Write(panel);
    }

    private static void ConfigureSettings()
    {
        AnsiConsole.Write(new Rule("[blue]Configuration[/]").RuleStyle("grey"));
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[yellow]Configuration is loaded from appsettings.json and user secrets.[/]");
        AnsiConsole.MarkupLine("[grey]Use 'dotnet user-secrets' command to manage secrets.[/]");
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[cyan]Example:[/] dotnet user-secrets set \"ExtractionApi:ApiKey\" \"your-api-key\"");
    }

    private static void WaitForContinue()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Markup("[grey]Press [green]Enter[/] to continue...[/]");
        System.Console.ReadLine();
    }

    private async Task GenerateSchemaAsync(CancellationToken cancellationToken)
    {
        var command = this.serviceProvider.GetRequiredService<GenerateSchemaCommand>();
        await command.ExecuteAsync(cancellationToken);
    }

    private async Task ExtractDataAsync(CancellationToken cancellationToken)
    {
        var command = this.serviceProvider.GetRequiredService<ExtractDataCommand>();
        await command.ExecuteAsync(cancellationToken);
    }

    private async Task ListJobsAsync(CancellationToken cancellationToken)
    {
        var command = this.serviceProvider.GetRequiredService<ListJobsCommand>();
        await command.ExecuteAsync(cancellationToken);
    }
}
