using SmartServiceDesk.Models.ViewModels;

namespace SmartServiceDesk.Services.Interfaces
{
    public interface ITicketService 
    {
        Task<int> CreateTicketAsync(TicketCreateViewModel model, string createdByUserId);
        Task<List<TicketListViewModel>> GetTicketsAsync(); //Fetching tickets without any filters or restrictions
        Task<IReadOnlyList<TicketListViewModel>> GetTicketsAsync(string userId, string role);
    }
}
