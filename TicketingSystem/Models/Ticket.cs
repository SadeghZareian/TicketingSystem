namespace TicketingSystem.Models
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedByUserId { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public ApplicationUser? AssignedToUser { get; set; }
    }

    public enum TicketStatus
    {
        Open = 0,
        InProgress = 1,
        Closed = 2
    }

    public enum TicketPriority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }
}
