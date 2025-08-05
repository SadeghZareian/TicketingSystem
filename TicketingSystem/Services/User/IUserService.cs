using TicketingSystem.Models;

namespace TicketingSystem.Services.User
{
    public interface IUserService
    {
        Task<string> GenerateToken(ApplicationUser user);
        Task SeedUsersAsync();
        bool VerifyPassword(string password, ApplicationUser user);
    }
}
