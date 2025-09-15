using LibraryProject.EntityFramework.Context;
using LibraryProject.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryProject.Repositories.Books
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        private readonly DbSet<Book> _dbSet;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Book>();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            var book = await _dbSet.FindAsync(id);
            return book ?? new Book();
        }

        public async Task<List<Book>> GetAllAsync(int? year, string? searchText)
        {
            var query = _context.Books.AsQueryable();

            if (year.HasValue)
                query = query.Where(b => b.YearPublished == year.Value);

            if (!string.IsNullOrEmpty(searchText))
                query = query.Where(b => b.Name.Contains(searchText));

            return await query.ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _dbSet.FindAsync(id);
            if (book != null)
            {
                _dbSet.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Book book)  
        {
            _dbSet.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task CreateAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }
    }
}
