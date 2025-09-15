using LibraryProject.Models;
using LibraryProject.Services.Books;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private object _service;
        private List<Book> book;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("{id}")]
        public async Task<Book> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            return book;
        }

        [HttpGet]
        public async Task<List<Book>> GetAll([FromQuery] int? year, [FromQuery] string? searchText)
        {
            var books = await _bookService.GetAllAsync(year, searchText);
            return books.ToList();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();
            
            await _bookService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            if (id != book.Id)
                return BadRequest("Id does not match");

            var existingBook = await _bookService.GetByIdAsync(id);
            if (existingBook == null)
                return NotFound();

            await _bookService.UpdateAsync(book);
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest("Book is null");
            }
            await _bookService.CreateAsync(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        //  +   GetAll (yearpublish,name(içinde harff olanları getirsin) )
        //  +   Delete (id)
        //  +   Update (Book book)
        //  +   Create (Book book)
    }
}
