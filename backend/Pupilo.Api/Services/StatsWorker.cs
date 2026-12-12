using Microsoft.Extensions.Options;
using Pupilo.Api.Models;

namespace Pupilo.Api.Services;

public class StatsWorker(IServiceScopeFactory scopes, IOptions<DecayOptions> options, ILogger<StatsWorker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.TickSeconds));
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    await scope.ServiceProvider.GetRequiredService<PetStatsService>().TickAllAsync();
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    log.LogError(e, "Stats tick failed; retrying next tick");
                }
            }
        }
        catch (OperationCanceledException) { /* shutdown */ }
    }
}
