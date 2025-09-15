using LibraryProject.Models;

namespace LibraryProject.Repositories.Books
{
    public interface IBookRepository
    {
        Task<Book> GetByIdAsync(int id);
        Task<List<Book>> GetAllAsync(int? year, string? searchText);
        Task DeleteAsync(int id);
        Task UpdateAsync(Book book);
        Task CreateAsync(Book book);


    }
}
