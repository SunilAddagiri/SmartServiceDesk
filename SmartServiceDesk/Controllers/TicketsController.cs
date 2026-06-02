using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartServiceDesk.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartServiceDesk.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using SmartServiceDesk.Models.Domain;
using System.Reflection.Metadata.Ecma335;

namespace SmartServiceDesk.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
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
            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                CategoryId = model.CategoryId,
                DepartmentId = model.DepartmentId,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Create));
        }
        public async Task LoadDropdownAsync(TicketCreateViewModel model)
        {
            model.Categories = await _context.Categories
                                    .Where(c => c.IsActive)
                                    .OrderBy(c => c.Name)
                                    .Select(c => new SelectListItem()
                                    {
                                        Value = c.Id.ToString(),
                                        Text = c.Name,
                                    })
                                    .ToListAsync();
            model.Departments = await _context.Departments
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
