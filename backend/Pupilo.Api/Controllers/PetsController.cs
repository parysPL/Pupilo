using Microsoft.AspNetCore.Mvc;
using Pupilo.Api.Models;
using Pupilo.Api.Services;

namespace Pupilo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController(PetStatsService pets) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PetDto>> Create(CreatePetRequest req)
    {
        var name = req.Name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 50)
        {
            ModelState.AddModelError("name", "Imię jest wymagane (1-50 znaków).");
            return ValidationProblem(ModelState);
        }
        var variant = req.Variant ?? "a";
        if (variant is not ("a" or "b"))
        {
            ModelState.AddModelError("variant", "Wygląd to 'a' lub 'b'.");
            return ValidationProblem(ModelState);
        }
        var pet = await pets.CreateAsync(name, variant);
        return CreatedAtAction(nameof(Get), new { id = pet.Id }, PetDto.From(pet));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PetDto>> Get(Guid id) =>
        await pets.GetAsync(id) is { } pet ? PetDto.From(pet) : NotFound();
}
