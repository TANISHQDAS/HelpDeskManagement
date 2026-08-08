using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: /Ticket or /Ticket/Index
        public async Task<IActionResult> Index(string? status, string? searchString)
        {
            List<Ticket> tickets;

            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                tickets = await _ticketService.GetTicketsByStatusAsync(status);
            }
            else
            {
                tickets = await _ticketService.GetAllTicketsAsync();
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim().ToLower();
                tickets = tickets.Where(t => 
                    t.Title.ToLower().Contains(term) || 
                    t.Description.ToLower().Contains(term) || 
                    t.RaisedBy.ToLower().Contains(term)
                ).ToList();
            }

            // Fetch overall counts for dashboard header metrics
            var allTickets = await _ticketService.GetAllTicketsAsync();
            ViewBag.TotalCount = allTickets.Count;
            ViewBag.OpenCount = allTickets.Count(t => t.Status.Equals("Open", StringComparison.OrdinalIgnoreCase));
            ViewBag.InProgressCount = allTickets.Count(t => t.Status.Equals("In Progress", StringComparison.OrdinalIgnoreCase));
            ViewBag.ClosedCount = allTickets.Count(t => t.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase));
            ViewBag.CurrentStatusFilter = status ?? "All";
            ViewBag.SearchString = searchString ?? "";

            return View(tickets);
        }

        // GET: /Ticket/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: /Ticket/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket #{id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // GET: /Ticket/Create
        public IActionResult Create()
        {
            var ticket = new Ticket
            {
                Status = "Open", // Hardcoded initial status per requirement
                CreatedDate = DateTime.Now
            };
            return View(ticket);
        }

        // POST: /Ticket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            // Status is hardcoded and set to Open
            ticket.Status = "Open";
            ticket.CreatedDate = DateTime.Now;

            if (string.IsNullOrWhiteSpace(ticket.Title) || string.IsNullOrWhiteSpace(ticket.RaisedBy))
            {
                ModelState.AddModelError("", "Please fill in all required fields.");
                return View(ticket);
            }

            var createdTicket = await _ticketService.CreateTicketAsync(ticket);
            if (createdTicket != null)
            {
                TempData["SuccessMessage"] = $"Ticket #{createdTicket.Id} raised successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Unable to create ticket via Web API. Please check API connection.");
            return View(ticket);
        }

        // GET: /Ticket/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket #{id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // POST: /Ticket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket ticket)
        {
            if (id != ticket.Id)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(ticket.Title) || string.IsNullOrWhiteSpace(ticket.RaisedBy))
            {
                ModelState.AddModelError("", "Title and RaisedBy are required.");
                return View(ticket);
            }

            var result = await _ticketService.UpdateTicketAsync(ticket);
            if (result)
            {
                TempData["SuccessMessage"] = $"Ticket #{ticket.Id} updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Unable to update ticket via Web API. Please check API connection.");
            return View(ticket);
        }

        // GET: /Ticket/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket #{id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // POST: /Ticket/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _ticketService.DeleteTicketAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = $"Ticket #{id} deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete ticket #{id}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
