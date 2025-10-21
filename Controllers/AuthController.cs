using LibraryReservationSystemAPI.Entities;
using LibraryReservationSystemAPI.Model;
using LibraryReservationSystemAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace LibraryReservationSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        
        private readonly IAuthService service;
        public AuthController(IAuthService  service)
        {
          
            this.service = service;
        }

        [HttpPost("signup")]
        public async Task<ActionResult<User?>> Register(UserDto request)
        {
            var user = await service.RegisterAsync(request);
            if (user == null)
            
                return BadRequest("Username already exists");
                return Ok(user);
            
        }
        [HttpPost("login")]
        public async Task<ActionResult<LoginDto>> Login(LoginDto request)
        {
            var loginResponse = await service.LoginAsync(request);
            if (loginResponse == null)
                return BadRequest("Username/password is wrong");

            return Ok(loginResponse);
        }


        [HttpGet("user-endpoint")]
        [Authorize]
        public ActionResult authCheck()
        {
            return Ok();
        }
        [HttpGet("admin-endpoint")]
        [Authorize(Roles ="Admin")]

        public ActionResult AdminCheck()
        {
            return Ok();
        }
    }
}