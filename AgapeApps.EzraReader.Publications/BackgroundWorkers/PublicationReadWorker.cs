namespace AgapeApps.EzraReader.Publications.BackgroundWorkers;

using Microsoft.Extensions.Hosting;

internal sealed class PublicationReadWorker(
    IMediator mediator,
    ReadProcessor processor)
    : BackgroundService
{
    private const int MaxRetries = 3;
    private const int DegreeOfParallelism = 3;
    private const int ThrottleDelayMs = 500;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Log.Information("PublicationReadWorker started");

        try
        {
            await CheckReadAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            Log.Information("PublicationReadWorker cancelled");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "PublicationReadWorker crashed");
        }

        Log.Information("PublicationReadWorker finished");
    }

    private async Task CheckReadAsync(CancellationToken ct)
    {
        Log.Information("Checking publications for reading");

        var publications = await mediator.Send(
            new PublicationListQuery(),
            ct);

        if (publications == null || publications.Count == 0)
        {
            Log.Information("No publications found");
            return;
        }

        await Parallel.ForEachAsync(
            publications,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = DegreeOfParallelism,
                CancellationToken = ct
            },
            async (publication, token) =>
            {
                await TryReadWithRetryAsync(publication, token);

                await Task.Delay(
                    ThrottleDelayMs,
                    token);
            });
    }

    private async Task TryReadWithRetryAsync(
        Publication publication,
        CancellationToken ct)
    {
        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                Log.Information(
                    "Reading publication {Title}",
                    publication.Title);

                await processor.ProcessReadAsync(publication);

                return;
            }
            catch (Exception ex)
            {
                Log.Warning(
                    ex,
                    "Attempt {Attempt} failed for {Title}",
                    attempt,
                    publication.Title);

                if (attempt == MaxRetries)
                {
                    Log.Error(
                        "Giving up reading {Title}",
                        publication.Title);

                    return;
                }

                await Task.Delay(
                    attempt * 1000,
                    ct);
            }
        }
    }
}