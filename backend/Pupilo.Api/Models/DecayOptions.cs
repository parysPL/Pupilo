namespace Pupilo.Api.Models;

/// <summary>Tempa spadku w punktach na godzinę (sekcja "Decay" w konfiguracji). Głód spada najszybciej.</summary>
public class DecayOptions
{
    public double HungerPerHour { get; set; } = 6;
    public double EnergyPerHour { get; set; } = 3;
    public double MoodPerHour { get; set; } = 4;
    public double HygienePerHour { get; set; } = 3;
    public int TickSeconds { get; set; } = 10;
}
