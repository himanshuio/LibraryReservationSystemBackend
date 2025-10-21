using LibraryReservationSystemAPI.Entities;
using LibraryReservationSystemAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryReservationSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "User")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _service;

        public ReservationsController(IReservationService service)
        {
            _service = service;
        }

        [HttpPost("borrow/{bookId}")]
        public async Task<ActionResult> BorrowBook(int bookId)
        {
            var result = await _service.BorrowBookAsync(bookId, User.Identity!.Name!);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPost("return/{bookId}")]
        public async Task<ActionResult> ReturnBook(int bookId)
        {
            var result = await _service.ReturnBookAsync(bookId, User.Identity!.Name!);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<Reservation>>> GetMyReservations()
        {
            var reservations = await _service.GetUserReservationsAsync(User.Identity!.Name!);
            return Ok(reservations);
        }
    }
}
