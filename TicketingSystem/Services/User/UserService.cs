using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TicketingSystem.DataAccess;
using TicketingSystem.DTOs;
using TicketingSystem.Models;

namespace TicketingSystem.Services.User
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public UserService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public async Task RegisterAsync(RegisterRequest dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email already in use.");

            CreatePasswordHash(dto.Password, out byte[] hash, out byte[] salt);
            var user = new ApplicationUser
            {
                Email = dto.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = dto.Role,
                FullName = dto.FullName
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<string> GenerateToken(ApplicationUser user)
        {
            // Generate JWT
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task SeedUsersAsync()
        {
            if (!await _context.Users.AnyAsync())
            {
                await RegisterAsync(new RegisterRequest
                {
                    Email = "admin@gmail.com",
                    Password = "Admin@123",
                    Role = "Admin",
                    FullName = "Admin"
                });
                await RegisterAsync(new RegisterRequest
                {
                    Email = "sadegh@gmail.com",
                    Password = "Sadegh@123",
                    Role = "Employee",
                    FullName = "sadegh zareian"
                });
            }
        }

        private void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            using var hmac = new HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        public bool VerifyPassword(string password, ApplicationUser user)
        {
            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computed.SequenceEqual(user.PasswordHash);
        }
    }

}
