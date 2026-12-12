using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pupilo.Api.Data;
using Pupilo.Api.Models;
using Pupilo.Api.Services;

namespace Pupilo.Api.Tests;

public class DecayTests
{
    static readonly DateTime T0 = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    static readonly DecayOptions Rates = new();

    static Pet NewPet() => new() { Name = "Burek", LastUpdatedAt = T0 };

    [Fact]
    public void Stats_drop_by_rate_times_elapsed_hours_and_hunger_drops_fastest()
    {
        var p = NewPet();
        Assert.True(p.ApplyDecay(T0.AddHours(2), Rates));
        Assert.Equal(88, p.Hunger, 6);
        Assert.Equal(94, p.Energy, 6);
        Assert.Equal(92, p.Mood, 6);
        Assert.Equal(94, p.Hygiene, 6);
        Assert.Equal(T0.AddHours(2), p.LastUpdatedAt);
    }

    [Fact]
    public void Stats_never_go_below_zero_after_long_absence()
    {
        var p = NewPet();
        p.ApplyDecay(T0.AddDays(30), Rates);
        Assert.Equal([0, 0, 0, 0], [p.Hunger, p.Energy, p.Mood, p.Hygiene]);
    }

    [Theory]
    [InlineData(0)]   // brak upływu czasu
    [InlineData(-5)]  // zegar cofnięty
    public void No_change_when_no_time_passed(int minutes)
    {
        var p = NewPet();
        Assert.False(p.ApplyDecay(T0.AddMinutes(minutes), Rates));
        Assert.Equal(100, p.Hunger);
        Assert.Equal(T0, p.LastUpdatedAt);
    }

    [Fact]
    public async Task Stats_keep_dropping_while_player_is_away_and_are_persisted()
    {
        var clock = new FakeClock(T0);
        var opts = new DbContextOptionsBuilder<PupiloDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        PetStatsService Svc() => new(new PupiloDbContext(opts), Options.Create(Rates), clock); // nowy kontekst = nowe żądanie

        var id = (await Svc().CreateAsync("Burek")).Id;
        clock.Now = T0.AddMinutes(30); // gracz zamknął przeglądarkę na 30 min

        var pet = await Svc().GetAsync(id);
        Assert.Equal(97, pet!.Hunger, 6);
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
