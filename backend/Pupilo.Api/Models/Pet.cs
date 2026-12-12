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
}
