using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Pupilo.Api.Tests;

public class ErrorHandlingTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    // Unreachable database: any query throws, which stands in for an unhandled server error.
    private HttpClient Client() => factory
        .WithWebHostBuilder(b => b.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Timeout=1"))
        .CreateClient();

    private static async Task AssertProblem(HttpStatusCode status, HttpResponseMessage res)
    {
        Assert.Equal(status, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("Npgsql", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Unhandled_exception_returns_problem_without_details() =>
        await AssertProblem(HttpStatusCode.InternalServerError, await Client().GetAsync($"/api/pets/{Guid.NewGuid()}"));

    [Fact]
    public async Task Unknown_route_returns_problem() =>
        await AssertProblem(HttpStatusCode.NotFound, await Client().GetAsync("/api/nope"));

    [Fact]
    public async Task Invalid_name_returns_problem() =>
        await AssertProblem(HttpStatusCode.BadRequest, await Client().PostAsJsonAsync("/api/pets", new { name = " " }));
}
