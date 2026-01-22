// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace DocumentExtractor.Console.Commands;

/// <summary>
/// Command for generating JSON schema from a document.
/// </summary>
internal class GenerateSchemaCommand
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly ISchemaGenerationService schemaService;
    private readonly ILogger<GenerateSchemaCommand> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateSchemaCommand"/> class.
    /// </summary>
    /// <param name="schemaService">Schema generation service.</param>
    /// <param name="logger">Logger instance.</param>
    public GenerateSchemaCommand(ISchemaGenerationService schemaService, ILogger<GenerateSchemaCommand> logger)
    {
        this.schemaService = schemaService ?? throw new ArgumentNullException(nameof(schemaService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Executes the schema generation command.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            AnsiConsole.Write(new Rule("[blue]Generate Schema from Document[/]").RuleStyle("grey"));
            AnsiConsole.WriteLine();

            // Get file path from user
            var filePath = await AnsiConsole.AskAsync<string>("Enter the [green]file path[/]:", cancellationToken);

            if (!File.Exists(filePath))
            {
                AnsiConsole.MarkupLine("[red]Error:[/] File not found!");
                return;
            }

            // Optional: Get webhook URL
            var useWebhook = await AnsiConsole.ConfirmAsync("Do you want to provide a [yellow]webhook URL[/] for notifications?", false, cancellationToken);
            string? webhookUrl = null;

            if (useWebhook)
            {
                webhookUrl = await AnsiConsole.AskAsync<string>("Enter the [yellow]webhook URL[/]:", cancellationToken);
            }

            // Submit job
            await AnsiConsole.Status()
                .StartAsync("Submitting schema generation job...", async ctx =>
                {
                    var jobId = await this.schemaService.SubmitSchemaGenerationJobAsync(
                        filePath,
                        new Uri(webhookUrl),
                        cancellationToken: cancellationToken);

                    AnsiConsole.MarkupLine($"[green]✓[/] Job submitted successfully! Job ID: [cyan]{jobId}[/]");

                    ctx.Status("Waiting for schema generation to complete...");
                    ctx.Spinner(Spinner.Known.Dots);

                    var schema = await this.schemaService.WaitForSchemaAsync(
                        jobId,
                        timeout: TimeSpan.FromMinutes(5),
                        cancellationToken: cancellationToken);

                    AnsiConsole.WriteLine();
                    AnsiConsole.Write(new Rule("[green]Schema Generated Successfully[/]").RuleStyle("green"));
                    AnsiConsole.WriteLine();

                    // Display schema
                    var json = JsonSerializer.Serialize(schema, JsonOptions);

                    AnsiConsole.Write(new Panel(json)
                        .Header("[yellow]Generated Schema[/]")
                        .Border(BoxBorder.Rounded)
                        .BorderColor(Color.Yellow));
                });

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[green]Schema generation completed successfully![/]");
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error generating schema");
            AnsiConsole.WriteException(ex);
        }
    }
}
