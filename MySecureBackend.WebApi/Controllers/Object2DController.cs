using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.WebApi.Controllers;

[ApiController]
[Route("object2d")]
[Consumes("application/json")]
[Produces("application/json")]
[Authorize]
public class Object2DController : ControllerBase
{
    private readonly IObject2DRepository _repository;
    private readonly IAuthenticationService _authenticationService;

    public Object2DController(IObject2DRepository repository, IAuthenticationService authenticationService)
    {
        _repository = repository;
        _authenticationService = authenticationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Object2D>>> GetAll()
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var objects = await _repository.SelectAsync(currentUserId);
        return Ok(objects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Object2D>> GetById(Guid id)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var obj = await _repository.SelectAsync(id, currentUserId);

        if (obj == null)
            return NotFound();

        return Ok(obj);
    }

    [HttpGet("environment/{environment2DId}")]
    public async Task<ActionResult<IEnumerable<Object2D>>> GetByEnvironmentId(Guid environment2DId)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var objects = await _repository.SelectByEnvironmentIdAsync(environment2DId, currentUserId);
        return Ok(objects);
    }

    [HttpPost]
    public async Task<ActionResult<Object2D>> Create(Object2D obj)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var environmentBelongsToUser = await _repository.EnvironmentBelongsToUserAsync(obj.Environment2DId, currentUserId);

        if (!environmentBelongsToUser)
            return NotFound();

        obj.Id = Guid.NewGuid();

        await _repository.InsertAsync(obj);

        return Ok(obj);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Object2D>> Update(Guid id, Object2D obj)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var existingObject = await _repository.SelectAsync(id, currentUserId);

        if (existingObject == null)
            return NotFound();

        if (id != obj.Id)
            return BadRequest("Id in route does not match Id in body.");

        var environmentBelongsToUser = await _repository.EnvironmentBelongsToUserAsync(obj.Environment2DId, currentUserId);

        if (!environmentBelongsToUser)
            return NotFound();

        await _repository.UpdateAsync(obj);

        return Ok(obj);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var currentUserId = _authenticationService.GetCurrentAuthenticatedUserId()!;
        var existingObject = await _repository.SelectAsync(id, currentUserId);

        if (existingObject == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return Ok();
    }
}
