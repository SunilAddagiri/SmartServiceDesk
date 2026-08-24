using System.ComponentModel.DataAnnotations;
using SmartServiceDesk.Models.Identity;

namespace SmartServiceDesk.Models.Domain
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } =string.Empty;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? AssignedToUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByUserId { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? UpdatedByUser { get;set; }
        public ApplicationUser? AssignedToUser { get; set; }
    }
}
