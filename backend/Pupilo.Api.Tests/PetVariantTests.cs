using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pupilo.Api.Data;
using Pupilo.Api.Models;
using Pupilo.Api.Services;

namespace Pupilo.Api.Tests;

public class PetVariantTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Unknown_variant_is_rejected()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/pets", new { name = "Burek", variant = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Chosen_variant_is_stored_and_returned()
    {
        var opts = new DbContextOptionsBuilder<PupiloDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        PetStatsService Svc() => new(new PupiloDbContext(opts), Options.Create(new DecayOptions()), TimeProvider.System);

        var id = (await Svc().CreateAsync("Burek", "b")).Id;

        Assert.Equal("b", PetDto.From((await Svc().GetAsync(id))!).Variant);
    }
}