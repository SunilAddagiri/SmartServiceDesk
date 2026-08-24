using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartServiceDesk.Constants;
using SmartServiceDesk.Data;
using SmartServiceDesk.Models.Domain;
using SmartServiceDesk.Models.Identity;
using SmartServiceDesk.Models.ViewModels;
using SmartServiceDesk.Services.Interfaces;


namespace SmartServiceDesk.Services.Implementation
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TicketService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        public TicketService(ApplicationDbContext context, ILogger<TicketService> logger, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }
        public async Task<int> CreateTicketAsync(TicketCreateViewModel model, string createdByUserId)
        {
            _logger.LogInformation("Creating a new ticket for user {userId}",createdByUserId);

            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                CategoryId = model.CategoryId,
                DepartmentId = model.DepartmentId,

                Status = TicketStatus.Open,

                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow,

                UpdatedAt = null,
                UpdatedByUserId = null,

                AssignedToUserId = null,

                IsDeleted = false
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Ticket {TicketId} created successfully by user {UserId}",
                ticket.Id,createdByUserId);

            return ticket.Id;
        }
        public async Task<List<TicketListViewModel>> GetTicketsAsync()
        {
            return await _context.Tickets
                            .AsNoTracking()
                            .Where(t => !t.IsDeleted)
                            .OrderBy(t => t.CreatedAt)
                            .Select(t => new TicketListViewModel
                            {
                                Id = t.Id,
                                Title = t.Title,
                                Category = t.Category!.Name,
                                Department = t.Department!.Name,
                                Priority = t.Priority.ToString(),
                                Status= t.Status.ToString(),
                                CreatedAt = t.CreatedAt
                            }).ToListAsync();
        }

        public async Task<IReadOnlyList<TicketListViewModel>> GetTicketsAsync(string userId, string role)
        {
            var query = _context.Tickets.AsNoTracking().Where(t => !t.IsDeleted);

            if (role == AppRoles.Employee)
            {
                query = query.Where(t => t.CreatedByUserId == userId);
            }
            else if (role == AppRoles.SupportAgent)
            {
                query = query.Where(t=> t.AssignedToUserId == userId);
            }
            else if ( role == AppRoles.Manager)
            {
                var user = await _userManager.Users
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(u => u.Id == userId);
                
                if(user?.DepartmentId ==null)
                {
                    return Array.Empty<TicketListViewModel>();
                }
                query = query.Where(t => t.DepartmentId == user.DepartmentId.Value);

            }

                return await query
                                .OrderByDescending(t=>t.CreatedAt)
                                .Select( t=> new TicketListViewModel
                                {
                                    Id=t.Id,
                                    Title = t.Title,
                                    Category = t.Category!.Name,
                                    Department = t.Department!.Name,
                                    Priority = t.Priority.ToString(),
                                    Status = t.Status.ToString(),
                                    CreatedAt = t.CreatedAt,
                                    // this is for tracking the createdBy which user and if createdByUser is null we will assign "Unassigned"
                                    CreatedBy = t.CreatedByUser !=null ?t.CreatedByUser.FullName :"Unassigned",
                                    //this is to track assignedto which user if null we will assign Unassigned 
                                    AssignedTo = t.AssignedToUser !=null ?t.AssignedToUser.FullName:"Unassigned"
                                }).ToListAsync();
        }
    }
}
