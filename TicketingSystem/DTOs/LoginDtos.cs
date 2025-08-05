namespace TicketingSystem.DTOs
{
    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }    
    
    public class LoginResult: ResultModel
    {
        public string Token { get; set; } = null!;
    }
}
