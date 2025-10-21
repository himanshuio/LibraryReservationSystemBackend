using LibraryReservationSystemAPI.Context;
using LibraryReservationSystemAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryReservationSystemAPI.Services
{
    public class ReservationService : IReservationService
    {
        private readonly authDbContext _context;

        public ReservationService(authDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> BorrowBookAsync(int bookId, string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return (false, "User not found");

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return (false, "Book not found");

            if (book.AvailableCopies <= 0) return (false, "Book not available");

            bool alreadyBorrowed = await _context.Reservations.AnyAsync(r => r.BookId == bookId && r.UserId == user.Id && r.ReturnDate == null);
            if (alreadyBorrowed) return (false, "Already borrowed");

            var reservation = new Reservation
            {
                BookId = bookId,
                UserId = user.Id,
                BorrowDate = DateTime.UtcNow
            };

            book.AvailableCopies--;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return (true, "Book borrowed successfully");
        }

        public async Task<(bool Success, string Message)> ReturnBookAsync(int bookId, string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return (false, "User not found");

            var reservation = await _context.Reservations.FirstOrDefaultAsync(r => r.BookId == bookId && r.UserId == user.Id && r.ReturnDate == null);
            if (reservation == null) return (false, "No active reservation found");

            reservation.ReturnDate = DateTime.UtcNow;

            var book = await _context.Books.FindAsync(bookId);
            if (book != null) book.AvailableCopies++;

            await _context.SaveChangesAsync();

            return (true, "Book returned successfully");
        }

        public async Task<IEnumerable<Reservation>> GetUserReservationsAsync(string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return new List<Reservation>();

            return await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.UserId == user.Id)
                .ToListAsync();
        }
    }
}
