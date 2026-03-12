using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .OrderBy(b => b.Title)
                .ToListAsync();

            return View(books);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BorrowRecords)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        public async Task<IActionResult> Create()
        {
            var authors = await _context.Authors
                .OrderBy(a => a.FirstName)
                .ThenBy(a => a.LastName)
                .ToListAsync();

            ViewBag.AuthorId = new SelectList(authors, "Id", "FullName");

            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (book.TotalCopies < 1)
                ModelState.AddModelError("TotalCopies", "TotalCopies must be at least 1.");

            if (book.AvailableCopies != book.TotalCopies)
                ModelState.AddModelError("AvailableCopies", "AvailableCopies must equal TotalCopies when creating.");

            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key}: {error.ErrorMessage}");
                    }
                }

                var authors = await _context.Authors
                    .OrderBy(a => a.FirstName)
                    .ThenBy(a => a.LastName)
                    .ToListAsync();

                ViewBag.AuthorId = new SelectList(authors, "Id", "FullName", book.AuthorId);

                return View(book);
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Borrow(int bookId)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
                return NotFound();

            if (book.AvailableCopies <= 0)
            {
                TempData["Error"] = "No copies available";
                return RedirectToAction(nameof(Details), new { id = book.Id });
            }

            var borrowRecord = new BorrowRecord
            {
                BookId = book.Id,
                DueDate = DateTime.Today.AddDays(14)
            };

            ViewBag.BookTitle = book.Title;
            ViewBag.AvailableCopies = book.AvailableCopies;

            return View(borrowRecord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(BorrowRecord borrowRecord)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == borrowRecord.BookId);

            if (book == null)
                return NotFound();

            if (book.AvailableCopies <= 0)
                ModelState.AddModelError(string.Empty, "No copies available");

            if (string.IsNullOrWhiteSpace(borrowRecord.StudentName))
                ModelState.AddModelError("StudentName", "Student name is required.");

            if (borrowRecord.DueDate < DateTime.Today)
                ModelState.AddModelError("DueDate", "Due date cannot be in the past.");

            if (!ModelState.IsValid)
            {
                ViewBag.BookTitle = book.Title;
                ViewBag.AvailableCopies = book.AvailableCopies;
                return View(borrowRecord);
            }

            borrowRecord.BorrowDate = DateTime.Now;
            borrowRecord.ReturnDate = null;

            _context.BorrowRecords.Add(borrowRecord);
            book.AvailableCopies -= 1;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = book.Id });
        }
    }
}