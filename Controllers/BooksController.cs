using LibraryReservationSystemAPI.Entities;
using LibraryReservationSystemAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryReservationSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        // ✅ Get all books (public)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            var books = await _service.GetAllBooksAsync();
            return Ok(books);
        }

        // ✅ Get a book by Id (public)
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _service.GetBookByIdAsync(id);
            if (book == null)
                return NotFound("Book not found");

            return Ok(book);
        }

        // ✅ Add a new book (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Book>> AddBook(Book book)
        {
            var newBook = await _service.AddBookAsync(book);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        // ✅ Update an existing book (Admin only)
        [HttpPut("update{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Book>> UpdateBook(int id, Book book)
        {
            var updatedBook = await _service.UpdateBookAsync(id, book);
            if (updatedBook == null)
                return NotFound("Book not found");

            return Ok(updatedBook);
        }

        // ✅ Delete a book (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            var deleted = await _service.DeleteBookAsync(id);
            if (!deleted)
                return NotFound("Book not found");

            return NoContent();
        }
    }
}
