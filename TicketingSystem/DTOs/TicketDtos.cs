using System.ComponentModel.DataAnnotations;
using TicketingSystem.Models;

namespace TicketingSystem.DTOs
{
    public class SaveTicketRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }
    public class TicketResponseModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? AssignedToUserName { get; set; }
    }

    public class UpdateTicketRequest
    {
        public TicketStatus? Status { get; set; }
        public Guid? AssignedToUserId { get; set; }
    }

    public class TicketStatusCountModel
    {
        public string StatusName { get; set; }
        public TicketStatus Status { get; set; }
        public int Count { get; set; }
    }
}
