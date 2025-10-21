using LibraryReservationSystemAPI.Entities;

namespace LibraryReservationSystemAPI.Services
{
    public interface IReservationService
    {
        Task<(bool Success, string Message)> BorrowBookAsync(int bookId, string username);
        Task<IEnumerable<Reservation>> GetUserReservationsAsync(string username);
        Task<(bool Success, string Message)> ReturnBookAsync(int bookId, string username);
    }
}