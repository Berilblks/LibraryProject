using System.ComponentModel.DataAnnotations;

namespace LibraryProject.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Author { get; set; }
        public int YearPublished { get; set; }
        public int PageCount { get; set; }
        public string? Genre { get; set; }
        public string? ISBN { get; set; }

    }
}
