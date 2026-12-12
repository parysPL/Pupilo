namespace Pupilo.Api.Models;

/// <summary>Wszystkie statystyki mają zakres 0-100, gdzie 100 = w pełni zaspokojona potrzeba (Hunger 100 = najedzony).</summary>
public class Pet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public double Hunger { get; set; } = 100;
    public double Energy { get; set; } = 100;
    public double Mood { get; set; } = 100;
    public double Hygiene { get; set; } = 100;
    /// <summary>Czas UTC ostatniego naliczenia spadku; punkt odniesienia dla upływu czasu.</summary>
    public DateTime LastUpdatedAt { get; set; }

    /// <summary>Nowa wartość = max(0, stara - tempo * upływ czasu). Zwraca false, gdy czas nie upłynął.</summary>
    public bool ApplyDecay(DateTime nowUtc, DecayOptions o)
    {
        var hours = (nowUtc - LastUpdatedAt).TotalHours;
        if (hours <= 0) return false; // zegar cofnięty lub brak upływu: nic nie liczymy
        Hunger = Math.Max(0, Hunger - o.HungerPerHour * hours);
        Energy = Math.Max(0, Energy - o.EnergyPerHour * hours);
        Mood = Math.Max(0, Mood - o.MoodPerHour * hours);
        Hygiene = Math.Max(0, Hygiene - o.HygienePerHour * hours);
        LastUpdatedAt = nowUtc;
        return true;
    }
}

/// <summary>Tempa spadku w punktach na godzinę (sekcja "Decay" w konfiguracji). Głód spada najszybciej.</summary>
public class DecayOptions
{
    public double HungerPerHour { get; set; } = 6;
    public double EnergyPerHour { get; set; } = 3;
    public double MoodPerHour { get; set; } = 4;
    public double HygienePerHour { get; set; } = 3;
    public int TickSeconds { get; set; } = 10;
}
