using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using TicketingSystem.DataAccess;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using TicketingSystem.DTOs;
using TicketingSystem.Services.User;

namespace TicketingSystem.Controllers
{
    [Route("[controller]")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IUserService _userService;
        public AuthController(AppDbContext context, IConfiguration config,
            IUserService userService)
        {
            _context = context;
            _config = config;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResult>> Login([FromBody] LoginRequest dto)
        {
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !_userService.VerifyPassword(dto.Password, user))
                return Unauthorized("Invalid credentials.");

            var token = await _userService.GenerateToken(user);

            var result = new LoginResult()
            {
                Success = true,
                Token = token
            };

            return result;

        }
    }
}
