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
}