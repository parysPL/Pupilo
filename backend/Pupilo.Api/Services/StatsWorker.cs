using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Pupilo.Api.Hubs;
using Pupilo.Api.Models;

namespace Pupilo.Api.Services;

public class StatsWorker(IServiceScopeFactory scopes, IHubContext<PetHub> hub, IOptions<DecayOptions> options, ILogger<StatsWorker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.TickSeconds));
        log.LogInformation("Stats worker started, tick every {TickSeconds} s", options.Value.TickSeconds);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    foreach (var pet in await scope.ServiceProvider.GetRequiredService<PetStatsService>().TickAllAsync())
                        await hub.Clients.Group(PetHub.Group(pet.Id)).SendAsync("PetUpdated", PetDto.From(pet), ct);
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    log.LogError(e, "Stats tick failed; retrying next tick");
                }
            }
        }
        catch (OperationCanceledException) { /* shutdown */ }
        finally
        {
            log.LogInformation("Stats worker stopped");
        }
    }
}
