using Bookweb.Models;
using Microsoft.AspNetCore.Mvc;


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
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateBookViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }
            Book book = new Book
            {
                Title = form.Title,
                Author = form.Author
            };
            _context.Books.Add(book);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id && x.IsRead == false);

            if (book != null) 
            {
                book.IsRead = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarkAsUnread(int id)
        {
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id && x.IsRead == true);

            if (book != null)
            {
                book.IsRead = false;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    } 
}
