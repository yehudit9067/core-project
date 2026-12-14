using Microsoft.AspNetCore.Mvc;
using TravelApi.Interfaces;
using TravelApi.Models;
using TravelApi.Services;

namespace TravelApi.Controllers;

/// <summary>
/// קונטרולר REST עבור משתמשים.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service) => _service = service;

    /// <summary>GET /api/users</summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<User>> GetAll() => Ok(_service.GetAll());

    /// <summary>GET /api/users/{id}</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> Get(Guid id) =>
        _service.Get(id) is { } user ? Ok(user) : NotFound();

    /// <summary>POST /api/users</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<User> Create(UserRequest request)
    {
        var validationError = UserValidator.Validate(request);
        if (validationError is not null)
        {
            return BadRequest(new { error = validationError });
        }

        var user = _service.Add(request);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    /// <summary>PUT /api/users/{id}</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> Update(Guid id, UserRequest request)
    {
        var validationError = UserValidator.Validate(request);
        if (validationError is not null)
        {
            return BadRequest(new { error = validationError });
        }

        var user = _service.Update(id, request);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>DELETE /api/users/{id}</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id) =>
        _service.Delete(id) ? NoContent() : NotFound();
}
