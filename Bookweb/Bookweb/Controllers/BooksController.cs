using Bookweb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;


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
            Book? book = _context.Books.FirstOrDefault((x) => x.Id == id && !x.IsRead);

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
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id && x.IsRead);

            if (book != null)
            {
                book.IsRead = false;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id);

            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return RedirectToAction("Index");
            }
            EditBookViewModel form = new EditBookViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
            };
            return View(form);
        }
        [HttpPost]
        public IActionResult Edit(EditBookViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }
            Book? book = _context.Books.FirstOrDefault(x => x.Id == form.Id);
            if (book != null)
            {
                book.Title = form.Title;
                book.Author = form.Author;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

