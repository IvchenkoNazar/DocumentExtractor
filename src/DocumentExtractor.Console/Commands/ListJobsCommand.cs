// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace DocumentExtractor.Console.Commands;

/// <summary>
/// Command for listing extraction job history.
/// </summary>
internal class ListJobsCommand
{
    private readonly IExtractionService extractionService;
    private readonly ILogger<ListJobsCommand> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListJobsCommand"/> class.
    /// </summary>
    /// <param name="extractionService">Extraction service.</param>
    /// <param name="logger">Logger instance.</param>
    public ListJobsCommand(IExtractionService extractionService, ILogger<ListJobsCommand> logger)
    {
        this.extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Executes the list jobs command.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            AnsiConsole.Write(new Rule("[blue]Job History[/]").RuleStyle("grey"));
            AnsiConsole.WriteLine();

            var page = await AnsiConsole.AskAsync("Enter [green]page number[/]:", 1, cancellationToken);
            var pageSize = await AnsiConsole.AskAsync("Enter [green]page size[/]:", 10, cancellationToken);

            await AnsiConsole.Status()
                .StartAsync("Fetching job history...", async ctx =>
                {
                    var jobs = await this.extractionService.GetJobHistoryAsync(page, pageSize, cancellationToken);

                    if (jobs == null || jobs.Count == 0)
                    {
                        AnsiConsole.MarkupLine("[yellow]No jobs found.[/]");
                        return;
                    }

                    AnsiConsole.WriteLine();
                    DisplayJobsTable(jobs);
                });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error fetching job history");
            AnsiConsole.WriteException(ex);
        }
    }

    private static void DisplayJobsTable(IReadOnlyList<ExtractionJob> jobs)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue)
            .AddColumn(new TableColumn("[yellow]Job ID[/]").Centered())
            .AddColumn(new TableColumn("[green]Type[/]").Centered())
            .AddColumn(new TableColumn("[cyan]Status[/]").Centered())
            .AddColumn(new TableColumn("[grey]Created At[/]"))
            .AddColumn(new TableColumn("[grey]Tokens[/]").RightAligned());

        foreach (var job in jobs)
        {
            var statusColor = job.Status switch
            {
                ExtractionJobStatus.Completed => "green",
                ExtractionJobStatus.Failed => "red",
                ExtractionJobStatus.InProgress => "yellow",
                _ => "grey",
            };

            table.AddRow(
                $"[cyan]{job.JobId[..Math.Min(8, job.JobId.Length)]}...[/]",
                $"[blue]{job.JobType}[/]",
                $"[{statusColor}]{job.Status}[/]",
                job.Timestamps.Created.ToString("yyyy-MM-dd HH:mm"),
                job.Usage?.Tokens.ToString() ?? "N/A");
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[grey]Showing {jobs.Count} jobs[/]");
    }
}
