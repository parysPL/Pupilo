using Microsoft.EntityFrameworkCore;
using Pupilo.Api.Models;

namespace Pupilo.Api.Data;

public class PupiloDbContext(DbContextOptions<PupiloDbContext> options) : DbContext(options)
{
    public DbSet<Pet> Pets => Set<Pet>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Pet>().Property(p => p.Name).HasMaxLength(50);
        b.Entity<Pet>().Property(p => p.Variant).HasMaxLength(1);
    }
}
