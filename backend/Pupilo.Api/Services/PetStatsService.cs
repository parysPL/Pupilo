using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pupilo.Api.Data;
using Pupilo.Api.Models;

namespace Pupilo.Api.Services;

public class PetStatsService(PupiloDbContext db, IOptions<DecayOptions> options, TimeProvider time)
{
    public async Task<Pet> CreateAsync(string name, string variant = "a")
    {
        var pet = new Pet { Name = name, Variant = variant, LastUpdatedAt = time.GetUtcNow().UtcDateTime };
        db.Pets.Add(pet);
        await db.SaveChangesAsync();
        return pet;
    }

    /// <summary>Doliczanie zaległego czasu przy odczycie: stan jest poprawny także po długiej nieobecności gracza.</summary>
    public async Task<Pet?> GetAsync(Guid id)
    {
        var pet = await db.Pets.FindAsync(id);
        if (pet is not null && pet.ApplyDecay(time.GetUtcNow().UtcDateTime, options.Value))
            await db.SaveChangesAsync();
        return pet;
    }

    /// <summary>Cykliczne naliczanie dla wszystkich pupili; zwraca te, które się zmieniły.</summary>
    public async Task<List<Pet>> TickAllAsync()
    {
        var now = time.GetUtcNow().UtcDateTime;
        var changed = (await db.Pets.ToListAsync()).Where(p => p.ApplyDecay(now, options.Value)).ToList();
        if (changed.Count > 0) await db.SaveChangesAsync();
        return changed;
    }
}