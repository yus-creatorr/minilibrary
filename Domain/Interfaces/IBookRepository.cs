using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetBooksAsync();
    Task<Book?> GetBookAsync(int id);
    Task<List<Book>> GetBooksByAuthorAsync(int authorId);
    Task<int> AddBookAsync(Book book);
    Task<bool> UpdateBookAsync(Book book);
    Task<bool> DeleteBookAsync(int id);
}
