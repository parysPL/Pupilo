using Microsoft.EntityFrameworkCore;

namespace Pupilo.Api.Data;

public class PupiloDbContext(DbContextOptions<PupiloDbContext> options) : DbContext(options)
{
}
