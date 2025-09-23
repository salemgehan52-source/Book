using Microsoft.AspNetCore.Mvc;
using BookLibrary.Data;
using BookLibrary.Models;
using Microsoft.EntityFrameworkCore;
using BookLibrary.Services;
using BookLibrary.Models.Dtos;

namespace BookLibrary.Controllers
{
    public class BookController : Controller
    {
        private readonly BookLibraryContext _context;
        private readonly OpenLibraryService _openLibrary;

        public BookController(BookLibraryContext context, OpenLibraryService openLibrary)
        {
            _context = context;
            _openLibrary = openLibrary;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.ToListAsync();
            return View(books);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SearchExternal(string q)
        {
            ViewBag.Query = q;
            if (string.IsNullOrWhiteSpace(q))
            {
                return View();
            }

            var result = await _openLibrary.SearchAsync(q);
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> ImportFromExternal(string title, string author, int? year, string? description)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                TempData["Error"] = "Title and Author are required.";
                return RedirectToAction(nameof(SearchExternal));
            }

            var book = new BookLibrary.Models.Book
            {
                Title = title,
                Author = author,
                Year = year ?? 0,
                Description = description ?? ""
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Book imported successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
