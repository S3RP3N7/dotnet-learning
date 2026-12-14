using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using TicketWeb.Models;

namespace TicketWeb.Controllers
{
    public class TicketsController : Controller
    {
        private readonly TicketContext _context;

        public TicketsController(TicketContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Ticket> tickets = _context.Tickets.ToList();
            return View(tickets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateTicketViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            Ticket ticket = new Ticket
            {
                Title = form.Title,
                UsersAffected = form.UsersAffected,
                Category = form.Category,
            };

            ticket.Priority = PriorityCalculator.Calculate(form.UsersAffected, form.ProductionDown);

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Close(int id)
        {
            Ticket? ticket = _context.Tickets
                .FirstOrDefault(t => t.Id == id && t.Status != TicketStatus.Closed);

            if (ticket != null)
            {
                ticket.Status = TicketStatus.Closed;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ReOpen(int id)
        {
            Ticket? ticket = _context.Tickets
                .FirstOrDefault(t => t.Id == id && t.Status == TicketStatus.Closed);

            if (ticket != null)
            {
                ticket.Status = TicketStatus.Open;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Ticket? ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Ticket? ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return RedirectToAction("Index");
            }
            EditTicketViewModel form = new EditTicketViewModel
            {
                Id = ticket.Id,
                Title = ticket.Title,
                UsersAffected = ticket.UsersAffected,
                Category = ticket.Category,
            };
            return View(form);
        }
        [HttpPost]
        public IActionResult Edit(EditTicketViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }
            Ticket? ticket = _context.Tickets.FirstOrDefault(t => t.Id == form.Id);
            if (ticket != null)
            {
                ticket.Title = form.Title;
                ticket.UsersAffected = form.UsersAffected;
                ticket.Category = form.Category; 
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}