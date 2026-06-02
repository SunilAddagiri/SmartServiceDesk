using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartServiceDesk.Models.Domain;

namespace SmartServiceDesk.Models.ViewModels
{
    public class TicketCreateViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int DepartmentId { get; set; }
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> Departments { get; set; } = new();
        public List<SelectListItem> Priorities { get; set; } = new();
    }
}
