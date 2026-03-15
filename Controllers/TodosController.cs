using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using todo.Models;
using todo.Services;

namespace todo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Todo>>> GetAll() =>
        Ok(await _todoService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Todo>> GetById(string id)
    {
        var todo = await _todoService.GetByIdAsync(id);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<Todo>> Create(Todo todo)
    {
        todo.CreatedBy = User.FindFirstValue(ClaimTypes.Name);
        var created = await _todoService.CreateAsync(todo);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(string id, Todo updated)
    {
        var existing = await _todoService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        updated.Id = id;
        await _todoService.UpdateAsync(id, updated);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _todoService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _todoService.DeleteAsync(id);
        return NoContent();
    }
}