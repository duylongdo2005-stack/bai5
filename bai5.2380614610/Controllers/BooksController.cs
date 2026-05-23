using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bai5._2380614610.Models;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace bai5._2380614610.Controllers
{
    // Controller quản lý sách: danh sách, thêm, sửa, xóa, chi tiết
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BooksController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var books = await _db.Books.Include(b => b.Category).ToListAsync();
            var categories = await _db.Categories.ToListAsync();
            ViewData["Categories"] = categories;
            return View(books);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: /Books/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Categories"] = await _db.Categories.ToListAsync();
            return View();
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Title,Author,Price,Description,ImageCover,CategoryId")] Book book, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle uploaded image file from user's machine
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    Directory.CreateDirectory(uploads);
                    var fileName = Path.GetRandomFileName() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploads, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    // store relative path for use in views
                    book.ImageCover = Path.Combine("images", fileName).Replace('\\', '/');
                }

                _db.Add(book);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Thêm sách thành công";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = await _db.Categories.ToListAsync();
            return View(book);
        }

        // GET: /Books/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            ViewData["Categories"] = await _db.Categories.ToListAsync();
            return View(book);
        }

        // POST: /Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Author,Price,Description,ImageCover,CategoryId")] Book book, IFormFile? imageFile)
        {
            if (id != book.BookId) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    // If a new image was uploaded, save it and update ImageCover. Remove old file if present.
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                        Directory.CreateDirectory(uploads);
                        var fileName = Path.GetRandomFileName() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(uploads, fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                        // delete old image file if exists
                        if (!string.IsNullOrEmpty(book.ImageCover))
                        {
                            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.ImageCover.Replace('/', Path.DirectorySeparatorChar));
                            if (System.IO.File.Exists(oldPath))
                            {
                                System.IO.File.Delete(oldPath);
                            }
                        }
                        book.ImageCover = Path.Combine("images", fileName).Replace('\\', '/');
                    }

                    _db.Update(book);
                    await _db.SaveChangesAsync();
                    TempData["Message"] = "Cập nhật sách thành công";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.BookId)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = await _db.Categories.ToListAsync();
            return View(book);
        }

        // GET: /Books/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book != null)
            {
                _db.Books.Remove(book);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Xóa sách thành công";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id) => _db.Books.Any(e => e.BookId == id);
    }
}
