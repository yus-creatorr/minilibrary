using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;

    public BooksController(IBookRepository bookRepository, IAuthorRepository authorRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
    }

    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetBooks()
    {
        var books = await _bookRepository.GetBooksAsync();
        return Ok(books);
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _bookRepository.GetBookAsync(id);
        if (book is null)
            return NotFound(new { message = $"Книга с Id = {id} не найдена" });

        return Ok(book);
    }

    // GET: api/books/by-author/2
    [HttpGet("by-author/{authorId:int}")]
    public async Task<ActionResult<List<Book>>> GetBooksByAuthor(int authorId)
    {
        var books = await _bookRepository.GetBooksByAuthorAsync(authorId);
        return Ok(books);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<Book>> AddBook([FromBody] Book book)
    {
        var author = await _authorRepository.GetAuthorAsync(book.AuthorId);
        if (author is null)
            return BadRequest(new { message = $"Автор с AuthorId = {book.AuthorId} не существует" });

        var newId = await _bookRepository.AddBookAsync(book);
        book.Id = newId;
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
    {
        if (id != book.Id && book.Id != 0)
            return BadRequest(new { message = "Id в URL и в теле запроса не совпадают" });

        var author = await _authorRepository.GetAuthorAsync(book.AuthorId);
        if (author is null)
            return BadRequest(new { message = $"Автор с AuthorId = {book.AuthorId} не существует" });

        book.Id = id;
        var updated = await _bookRepository.UpdateBookAsync(book);
        if (!updated)
            return NotFound(new { message = $"Книга с Id = {id} не найдена" });

        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var deleted = await _bookRepository.DeleteBookAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Книга с Id = {id} не найдена" });

        return NoContent();
    }
}
