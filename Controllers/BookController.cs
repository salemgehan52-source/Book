using BookLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;


namespace BookLibrary.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> books = new List<Book>();
        private static int nextId = 1;
        public ActionResult Index()
        {
            return View(books);
        }

        public ActionResult Create()
        {
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                book.Id = nextId++;
                books.Add(book);
                return RedirectToAction("Index");
            }
            return View(book);
        }

        public ActionResult Edit(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book updatedBook)
        {
            if (ModelState.IsValid)
            {
                var book = books.FirstOrDefault(b => b.Id == updatedBook.Id);
                if (book == null) return NotFound();

                book.Title = updatedBook.Title;
                book.Author = updatedBook.Author;
                book.ISBN = updatedBook.ISBN;
                book.PublicationYear = updatedBook.PublicationYear;

                return RedirectToAction("Index");
            }
            return View(updatedBook);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
            }
            return RedirectToAction("Index");
        }
    }
}

