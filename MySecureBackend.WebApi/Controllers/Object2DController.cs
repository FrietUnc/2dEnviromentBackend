using Microsoft.AspNetCore.Mvc;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;

namespace MySecureBackend.WebApi.Controllers;

[ApiController]
[Route("object2d")]
[Consumes("application/json")]
[Produces("application/json")]
public class Object2DController : ControllerBase
{
    private readonly IObject2DRepository _repository;

    public Object2DController(IObject2DRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Object2D>>> GetAll()
    {
        var objects = await _repository.SelectAsync();
        return Ok(objects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Object2D>> GetById(Guid id)
    {
        var obj = await _repository.SelectAsync(id);

        if (obj == null)
            return NotFound();

        return Ok(obj);
    }

    [HttpGet("environment/{environment2DId}")]
    public async Task<ActionResult<IEnumerable<Object2D>>> GetByEnvironmentId(Guid environment2DId)
    {
        var objects = await _repository.SelectByEnvironmentIdAsync(environment2DId);
        return Ok(objects);
    }

    [HttpPost]
    public async Task<ActionResult<Object2D>> Create(Object2D obj)
    {
        obj.Id = Guid.NewGuid();

        await _repository.InsertAsync(obj);

        return Ok(obj);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Object2D>> Update(Guid id, Object2D obj)
    {
        var existingObject = await _repository.SelectAsync(id);

        if (existingObject == null)
            return NotFound();

        if (id != obj.Id)
            return BadRequest("Id in route does not match Id in body.");

        await _repository.UpdateAsync(obj);

        return Ok(obj);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var existingObject = await _repository.SelectAsync(id);

        if (existingObject == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return Ok();
    }
}