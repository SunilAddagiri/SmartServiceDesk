using System.ComponentModel.DataAnnotations;

namespace SmartServiceDesk.Models.Domain
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
