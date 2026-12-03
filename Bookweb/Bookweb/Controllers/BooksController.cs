using Bookweb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;

namespace Bookweb.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookContext _context;
        public BooksController(BookContext context) 
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Book> books = _context.Books.ToList();
            
            return View(books);
        }
    }
}
