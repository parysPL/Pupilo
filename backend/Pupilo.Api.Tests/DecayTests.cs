using Pupilo.Api.Models;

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
}
