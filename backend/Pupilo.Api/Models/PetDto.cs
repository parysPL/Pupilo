namespace Pupilo.Api.Models;

public record PetDto(Guid Id, string Name, string Variant, double Hunger, double Energy, double Mood, double Hygiene)
{
    public static PetDto From(Pet p) =>
        new(p.Id, p.Name, p.Variant, Math.Round(p.Hunger, 1), Math.Round(p.Energy, 1), Math.Round(p.Mood, 1), Math.Round(p.Hygiene, 1));
}

public record CreatePetRequest(string? Name, string? Variant = null);
