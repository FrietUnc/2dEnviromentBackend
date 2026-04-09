using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.WebApi.Controllers;

[ApiController]
[Route("environment2d")]
[Authorize]
public class Environment2DController : ControllerBase
{
    private readonly IEnvironment2DRepository _repository;
    private readonly IAuthenticationService _authenticationService;

    public Environment2DController(IEnvironment2DRepository repository, IAuthenticationService authenticationService)
    {
        _repository = repository;
        _authenticationService = authenticationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Environment2D>>> GetAll()
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var environments = await _repository.SelectAsync(currentUserId);
        return Ok(environments);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Environment2D environment)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        environment.Id = Guid.NewGuid();
        environment.OwnerUserId = currentUserId;

        await _repository.InsertAsync(environment);

        return Ok(environment);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Environment2D>> GetById(Guid id)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var environment = await _repository.SelectAsync(id, currentUserId);

        if (environment == null)
            return NotFound();

        return Ok(environment);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Environment2D>> Update(Guid id, Environment2D environment)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var existing = await _repository.SelectAsync(id, currentUserId);

        if (existing == null)
            return NotFound();

        if (id != environment.Id)
            return BadRequest("Id in route does not match Id in body.");

        environment.OwnerUserId = currentUserId;
        await _repository.UpdateAsync(environment);

        return Ok(environment);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var existing = await _repository.SelectAsync(id, currentUserId);

        if (existing == null)
            return NotFound();

        await _repository.DeleteAsync(id, currentUserId);

        return Ok();
    }
}
