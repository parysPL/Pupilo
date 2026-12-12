using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pupilo.Api.Data;
using Pupilo.Api.Models;
using Pupilo.Api.Services;

namespace Pupilo.Api.Tests;

public class OfflineDecayTests
{
    static readonly DateTime T0 = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Stats_keep_dropping_while_player_is_away_and_are_persisted()
    {
        var clock = new FakeClock(T0);
        var opts = new DbContextOptionsBuilder<PupiloDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        PetStatsService Svc() => new(new PupiloDbContext(opts), Options.Create(new DecayOptions()), clock); // nowy kontekst = nowe żądanie

        var id = (await Svc().CreateAsync("Burek")).Id;
        clock.Now = T0.AddMinutes(30); // gracz zamknął przeglądarkę na 30 min

        Assert.Equal(97, (await Svc().GetAsync(id))!.Hunger, 6);
        Assert.Empty(await Svc().TickAllAsync()); // GetAsync już doliczył czas, więc tick w tym samym momencie nic nie zmienia
        clock.Now = T0.AddHours(1);
        Assert.Single(await Svc().TickAllAsync());
        Assert.Equal(94, (await Svc().GetAsync(id))!.Hunger, 6); // zapisane w bazie, nie tylko w pamięci
    }

    sealed class FakeClock(DateTime start) : TimeProvider
    {
        public DateTime Now { get; set; } = start;
        public override DateTimeOffset GetUtcNow() => new(Now, TimeSpan.Zero);
    }
}
