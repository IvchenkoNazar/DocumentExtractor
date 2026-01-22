// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace DocumentExtractor.Console.Commands;

/// <summary>
/// Command for extracting data from documents using a schema.
/// </summary>
internal class ExtractDataCommand
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly IExtractionService extractionService;
    private readonly ILogger<ExtractDataCommand> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractDataCommand"/> class.
    /// </summary>
    /// <param name="extractionService">Extraction service.</param>
    /// <param name="logger">Logger instance.</param>
    public ExtractDataCommand(IExtractionService extractionService, ILogger<ExtractDataCommand> logger)
    {
        this.extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Executes the data extraction command.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            AnsiConsole.Write(new Rule("[blue]Extract Data from Document[/]").RuleStyle("grey"));
            AnsiConsole.WriteLine();

            // Get file path
            var filePath = await AnsiConsole.AskAsync<string>("Enter the [green]document file path[/]:", cancellationToken);

            if (!File.Exists(filePath))
            {
                AnsiConsole.MarkupLine("[red]Error:[/] File not found!");
                return;
            }

            // Get schema
            var schemaChoice = await AnsiConsole.PromptAsync(
                new SelectionPrompt<string>()
                    .Title("How would you like to provide the [yellow]schema[/]?")
                    .AddChoices("Enter schema JSON", "Load from file"),
                cancellationToken);

            ExtractionSchema? schema = null;

            if (schemaChoice == "Enter schema JSON")
            {
                var schemaJson = await AnsiConsole.AskAsync<string>("Enter the [yellow]schema JSON[/]:", cancellationToken);
                schema = JsonSerializer.Deserialize<ExtractionSchema>(schemaJson);
            }
            else
            {
                var schemaPath = await AnsiConsole.AskAsync<string>("Enter the [yellow]schema file path[/]:", cancellationToken);
                if (File.Exists(schemaPath))
                {
                    var schemaJson = await File.ReadAllTextAsync(schemaPath, cancellationToken);
                    schema = JsonSerializer.Deserialize<ExtractionSchema>(schemaJson);
                }
                else
                {
                    AnsiConsole.MarkupLine("[red]Error:[/] Schema file not found!");
                    return;
                }
            }

            if (schema == null)
            {
                AnsiConsole.MarkupLine("[red]Error:[/] Invalid schema!");
                return;
            }

            // Optional: Webhook URL
            var useWebhook = await AnsiConsole.ConfirmAsync("Do you want to provide a [yellow]webhook URL[/]?", false, cancellationToken);
            string? webhookUrl = null;

            if (useWebhook)
            {
                webhookUrl = await AnsiConsole.AskAsync<string>("Enter the [yellow]webhook URL[/]:", cancellationToken);
            }

            // Submit extraction job
            string jobId = string.Empty;
            await AnsiConsole.Status()
                .StartAsync("Submitting extraction job...", async ctx =>
                {
                    jobId = await this.extractionService.SubmitExtractionJobAsync(
                        filePath,
                        schema,
                        new Uri(webhookUrl),
                        cancellationToken);

                    AnsiConsole.MarkupLine($"[green]✓[/] Job submitted! Job ID: [cyan]{jobId}[/]");
                    AnsiConsole.WriteLine();

                    ctx.Status("Processing document...");
                    ctx.Spinner(Spinner.Known.Dots2);

                    // Poll for completion
                    var timeout = TimeSpan.FromMinutes(5);
                    var startTime = DateTime.UtcNow;

                    while (DateTime.UtcNow - startTime < timeout)
                    {
                        var job = await this.extractionService.GetJobStatusAsync(jobId, cancellationToken);

                        if (job?.Status == ExtractionJobStatus.Completed)
                        {
                            AnsiConsole.WriteLine();
                            AnsiConsole.Write(new Rule("[green]Extraction Completed[/]").RuleStyle("green"));
                            AnsiConsole.WriteLine();

                            // Display results
                            DisplayResults(job);
                            return;
                        }
                        else if (job?.Status == ExtractionJobStatus.Failed)
                        {
                            AnsiConsole.MarkupLine($"[red]✗[/] Job failed: {job.Error}");
                            return;
                        }

                        await Task.Delay(2000, cancellationToken);
                    }

                    AnsiConsole.MarkupLine("[yellow]⚠[/] Job is still processing. Check back later with job ID: [cyan]{0}[/]", jobId);
                });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error extracting data");
            AnsiConsole.WriteException(ex);
        }
    }

    private static void DisplayResults(ExtractionJob job)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue)
            .AddColumn(new TableColumn("[yellow]Property[/]").Centered())
            .AddColumn(new TableColumn("[green]Value[/]"));

        table.AddRow("[grey]Job ID[/]", $"[cyan]{job.JobId}[/]");
        table.AddRow("[grey]Status[/]", $"[green]{job.Status}[/]");
        table.AddRow("[grey]Completed At[/]", job.Timestamps.Completed?.ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A");

        if (job.Usage != null)
        {
            table.AddRow("[grey]Tokens Used[/]", job.Usage.Tokens.ToString());
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();

        if (job.Result != null)
        {
            var resultJson = JsonSerializer.Serialize(job.Result, JsonOptions);
            AnsiConsole.Write(new Panel(resultJson)
                .Header("[yellow]Extracted Data[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Yellow));
        }
    }
}
