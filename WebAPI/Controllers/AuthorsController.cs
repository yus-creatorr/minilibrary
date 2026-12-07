using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorRepository _repository;

    public AuthorsController(IAuthorRepository repository)
    {
        _repository = repository;
    }

    // GET: api/authors
    [HttpGet]
    public async Task<ActionResult<List<Author>>> GetAuthors()
    {
        var authors = await _repository.GetAuthorsAsync();
        return Ok(authors);
    }

    // GET: api/authors/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Author>> GetAuthor(int id)
    {
        var author = await _repository.GetAuthorAsync(id);
        if (author is null)
            return NotFound(new { message = $"Автор с Id = {id} не найден" });

        return Ok(author);
    }

    // POST: api/authors
    [HttpPost]
    public async Task<ActionResult<Author>> AddAuthor([FromBody] Author author)
    {
        var newId = await _repository.AddAuthorAsync(author);
        author.Id = newId;
        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
    }

    // PUT: api/authors/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuthor(int id, [FromBody] Author author)
    {
        if (id != author.Id && author.Id != 0)
            return BadRequest(new { message = "Id в URL и в теле запроса не совпадают" });

        author.Id = id;
        var updated = await _repository.UpdateAuthorAsync(author);
        if (!updated)
            return NotFound(new { message = $"Автор с Id = {id} не найден" });

        return NoContent();
    }

    // DELETE: api/authors/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var deleted = await _repository.DeleteAuthorAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Автор с Id = {id} не найден" });

        return NoContent();
    }
}
