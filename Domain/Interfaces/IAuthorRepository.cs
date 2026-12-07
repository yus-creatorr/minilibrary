using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task<List<Author>> GetAuthorsAsync();
    Task<Author?> GetAuthorAsync(int id);
    Task<int> AddAuthorAsync(Author author);
    Task<bool> UpdateAuthorAsync(Author author);
    Task<bool> DeleteAuthorAsync(int id);
}
