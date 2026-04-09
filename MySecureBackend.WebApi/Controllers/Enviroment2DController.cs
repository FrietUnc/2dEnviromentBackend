using Microsoft.AspNetCore.Mvc;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;

namespace MySecureBackend.WebApi.Controllers;

[ApiController]
[Route("environment2d")]
public class Environment2DController : ControllerBase
{
    private readonly IEnvironment2DRepository _repository;

    public Environment2DController(IEnvironment2DRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Environment2D>>> GetAll()
    {
        var environments = await _repository.SelectAsync();
        return Ok(environments);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Environment2D environment)
    {
        environment.Id = Guid.NewGuid();

        await _repository.InsertAsync(environment);

        return Ok(environment);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Environment2D>> GetById(Guid id)
    {
        var environment = await _repository.SelectAsync(id);

        if (environment == null)
            return NotFound();

        return Ok(environment);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Environment2D>> Update(Guid id, Environment2D environment)
    {
        var existing = await _repository.SelectAsync(id);

        if (existing == null)
            return NotFound();

        if (id != environment.Id)
            return BadRequest("Id in route does not match Id in body.");

        await _repository.UpdateAsync(environment);

        return Ok(environment);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var existing = await _repository.SelectAsync(id);

        if (existing == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return Ok();
    }
}