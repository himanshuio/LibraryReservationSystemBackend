using LibraryReservationSystemAPI.Entities;

namespace LibraryReservationSystemAPI.Services
{
    public interface IBookService
    {
        Task<Book> AddBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book?> UpdateBookAsync(int id, Book book);
    }
}