using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly ApplicationDbContext _context;

    public AuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        using var connection = _context.CreateConnection();
        const string sql = "SELECT id AS Id, name AS Name, country AS Country FROM authors ORDER BY id;";
        var authors = await connection.QueryAsync<Author>(sql);
        return authors.ToList();
    }

    public async Task<Author?> GetAuthorAsync(int id)
    {
        using var connection = _context.CreateConnection();
        const string sql = "SELECT id AS Id, name AS Name, country AS Country FROM authors WHERE id = @Id;";
        return await connection.QueryFirstOrDefaultAsync<Author>(sql, new { Id = id });
    }

    public async Task<int> AddAuthorAsync(Author author)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            INSERT INTO authors (name, country)
            VALUES (@Name, @Country)
            RETURNING id;";
        return await connection.ExecuteScalarAsync<int>(sql, author);
    }

    public async Task<bool> UpdateAuthorAsync(Author author)
    {
        using var connection = _context.CreateConnection();
        const string sql = @"
            UPDATE authors
            SET name = @Name, country = @Country
            WHERE id = @Id;";
        var rowsAffected = await connection.ExecuteAsync(sql, author);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        using var connection = _context.CreateConnection();
        const string sql = "DELETE FROM authors WHERE id = @Id;";
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
