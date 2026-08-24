using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartServiceDesk.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartServiceDesk.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using SmartServiceDesk.Models.Domain;
using SmartServiceDesk.Services.Interfaces;
using SmartServiceDesk.Constants;
using System.Security.Claims;

namespace SmartServiceDesk.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITicketService _ticketService;
        public TicketsController(ApplicationDbContext context, ITicketService ticketService)
        {
            _context = context;
            _ticketService = ticketService;
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new TicketCreateViewModel();
            await LoadDropdownAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( TicketCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownAsync(model);
                return View(model);
            }
            var userId = User.FindFirst(
                        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var ticketId = await _ticketService.CreateTicketAsync(model,userId);

            TempData["SuccessMessage"] = "Ticket created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [Authorize( Roles = $"{AppRoles.Admin},{AppRoles.Manager},{AppRoles.SupportAgent},{AppRoles.Employee}")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var role = User.Claims
                            .FirstOrDefault(c => c.Type == ClaimTypes.Role)
                            ?.Value;
            if(string.IsNullOrWhiteSpace(role))
            {
                return Forbid();
            }

            var tickets = await _ticketService.GetTicketsAsync(userId, role);
            //var tickets = await _ticketService.GetTicketsAsync(); old one which gets tickets for all roles now we updated for role of user logged=in we get tickets based on roles
            return View(tickets);
        }

        private async Task LoadDropdownAsync(TicketCreateViewModel model)
        {
            model.Categories = await _context.Categories
                                    .AsNoTracking()
                                    .Where(c => c.IsActive)
                                    .OrderBy(c => c.Name)
                                    .Select(c => new SelectListItem()
                                    {
                                        Value = c.Id.ToString(),
                                        Text = c.Name,
                                    })
                                    .ToListAsync();
            model.Departments = await _context.Departments
                                       .AsNoTracking() 
                                       .Where(d => d.IsActive)
                                       .OrderBy(d => d.Name)
                                       .Select(d => new SelectListItem()
                                       {
                                           Value = d.Id.ToString(),
                                           Text = d.Name
                                       })
                                       .ToListAsync();
            model.Priorities = Enum.GetValues<TicketPriority>()
                                .Select(p => new SelectListItem()
                                {
                                    Value = ((int)p).ToString(),
                                    Text = p.ToString()
                                })
                                .ToList();

        }
    }
}
