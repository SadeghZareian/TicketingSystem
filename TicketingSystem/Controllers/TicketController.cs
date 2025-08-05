using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using TicketingSystem.DataAccess;
using TicketingSystem.DTOs;
using TicketingSystem.Models;

namespace TicketingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TicketsController(AppDbContext db)
        {
            _db = db;
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private async Task<ApplicationUser> GetUser()
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == GetUserId());
            return user;
        }

        private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        private static TicketResponseModel MapTicket(Ticket t) => new TicketResponseModel
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedByUserId = t.CreatedByUserId,
            AssignedToUserId = t.AssignedToUserId,
            CreatedByUserName = t.CreatedByUser?.FullName,
            AssignedToUserName = t.AssignedToUser?.FullName
        };

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<TicketResponseModel>> Create([FromBody] SaveTicketRequest request)
        {
            var user = await GetUser();
            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedByUserId = user.Id,
            };
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            var result = new TicketResponseModel()
            {
                CreatedAt = ticket.CreatedAt,
                CreatedByUserName = user.FullName,
                CreatedByUserId = user.Id,
                Description = ticket.Description,
                Id = ticket.Id,
                Priority = ticket.Priority,
                Status = ticket.Status,
                Title = ticket.Title,
                UpdatedAt = ticket.UpdatedAt,
            };

            return result;
        }

        [HttpGet("my")]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<IEnumerable<TicketResponseModel>>> MyTickets()
        {
            var userId = GetUserId();
            var tickets = await _db.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Where(t => t.CreatedByUserId == userId)
                .OrderByDescending(t => t.UpdatedAt)
                .ToListAsync();

            return Ok(tickets.Select(MapTicket));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TicketResponseModel>>> GetAll()
        {
            var tickets = await _db.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .OrderByDescending(t => t.UpdatedAt)
                .ToListAsync();
            return Ok(tickets.Select(MapTicket));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TicketResponseModel>> Update([FromRoute] Guid id, [FromBody] UpdateTicketRequest request)
        {
            var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            if (request.Status.HasValue)
                ticket.Status = request.Status.Value;

            if (request.AssignedToUserId.HasValue)
                ticket.AssignedToUserId = request.AssignedToUserId;

            ticket.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            var updated = await _db.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstAsync(t => t.Id == id);

            return Ok(MapTicket(updated));
        }

        [HttpGet("stats")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TicketStatusCountModel>>> Stats()
        {
            var counts = await _db.Tickets
                .GroupBy(t => t.Status)
                .Select(g => new TicketStatusCountModel
                    { 
                        StatusName = g.Key.ToString(), 
                        Status = g.Key, 
                        Count = g.Count() 
                    }
                ).ToListAsync();

            return counts;
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<ActionResult<TicketResponseModel>> GetById([FromRoute] Guid id)
        {
            var ticket = await _db.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            var userId = GetUserId();
            var role = GetUserRole();
            var isCreator = ticket.CreatedByUserId == userId;
            var isAssignedAdmin = ticket.AssignedToUserId == userId && role == "Admin";

            if (!isCreator && !isAssignedAdmin)
            {
                return Forbid();
            }

            return Ok(MapTicket(ticket));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TicketResponseModel>> Delete([FromRoute] Guid id)
        {
            var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound();
            _db.Tickets.Remove(ticket);
            await _db.SaveChangesAsync();
            return Ok(MapTicket(ticket));
        }

    }
}
