using LibraryProject.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryProject.EntityFramework.Context
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        internal IEnumerable<object> Book()
        {
            return Books.Select(book => (object)book).ToList();
        }
    }
}
