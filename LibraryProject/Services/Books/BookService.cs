using LibraryProject.Models;
using LibraryProject.Repositories.Books;

namespace LibraryProject.Services.Books
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public Task<List<Book>> GetAllAsync(int? year, string? searchText)
        {
            return _bookRepository.GetAllAsync(year, searchText);
        }

        public async Task DeleteAsync(int id)
        {
            await _bookRepository.DeleteAsync(id);
        }

        public async Task UpdateAsync(Book book)
        {
            await _bookRepository.UpdateAsync(book);
        }

        public async Task CreateAsync(Book book)
        {
            await _bookRepository.CreateAsync(book);
        }
    }
}
