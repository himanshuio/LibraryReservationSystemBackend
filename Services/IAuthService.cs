using LibraryReservationSystemAPI.Entities;
using LibraryReservationSystemAPI.Model;

namespace LibraryReservationSystemAPI.Services
{
    public interface IAuthService
    {
        Task<LoginDto?> LoginAsync(LoginDto request);
        Task<User?> RegisterAsync(UserDto request);
    }
}