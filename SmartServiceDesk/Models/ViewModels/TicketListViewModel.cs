namespace SmartServiceDesk.Models.ViewModels
{
    public class TicketListViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category {  get; set; } = string.Empty;
        public string Department {  get; set; } = string.Empty;
        public string Priority {  get; set; } = string.Empty;
        public string Status {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string AssignedTo {  get; set; } = string.Empty;
    }
}
