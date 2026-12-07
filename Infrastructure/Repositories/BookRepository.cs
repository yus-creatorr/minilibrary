using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            SELECT id AS Id, title AS Title, published_year AS PublishedYear, author_id AS AuthorId
            FROM books
            ORDER BY id;";
        var books = await connection.QueryAsync<Book>(sql);
        return books.ToList();
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            SELECT id AS Id, title AS Title, published_year AS PublishedYear, author_id AS AuthorId
            FROM books
            WHERE id = @Id;";
        return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
    }

    public async Task<List<Book>> GetBooksByAuthorAsync(int authorId)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            SELECT id AS Id, title AS Title, published_year AS PublishedYear, author_id AS AuthorId
            FROM books
            WHERE author_id = @AuthorId
            ORDER BY id;";
        var books = await connection.QueryAsync<Book>(sql, new { AuthorId = authorId });
        return books.ToList();
    }

    public async Task<int> AddBookAsync(Book book)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            INSERT INTO books (title, published_year, author_id)
            VALUES (@Title, @PublishedYear, @AuthorId)
            RETURNING id;";
        return await connection.ExecuteScalarAsync<int>(sql, book);
    }

    public async Task<bool> UpdateBookAsync(Book book)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            UPDATE books
            SET title = @Title, published_year = @PublishedYear, author_id = @AuthorId
            WHERE id = @Id;";
        var rowsAffected = await connection.ExecuteAsync(sql, book);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        using var connection = _context.CreateConnection();
        const string sql = "DELETE FROM books WHERE id = @Id;";
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
