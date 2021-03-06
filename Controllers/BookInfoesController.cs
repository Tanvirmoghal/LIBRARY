using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LIBRARY.Models;

namespace LIBRARY.Controllers
{
    public class BookInfoesController : Controller
    {
        private readonly LIBRARYDbContext _context;

        public BookInfoesController(LIBRARYDbContext context)
        {
            _context = context;
        }

        // GET: BookInfoes
        public async Task<IActionResult> Index()
        {
            var lIBRARYDbContext = _context.BookInfos.Include(b => b.CatagoryNavigation);
            return View(await lIBRARYDbContext.ToListAsync());
        }

        // GET: BookInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookInfo = await _context.BookInfos
                .Include(b => b.CatagoryNavigation)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (bookInfo == null)
            {
                return NotFound();
            }

            return View(bookInfo);
        }

        // GET: BookInfoes/Create
        public IActionResult Create()
        {
            //ViewData["Catagory"] = new SelectList(_context.Categories, "CategoryID", "CategoryName");
            ViewData["Catagory"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: BookInfoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,BookName,AuthorName,CoAuthorName,Catagory,Edition,Publisher,PublishDate,Pages,Volume,IsbnNo,BookSelfNo,Location")] BookInfo bookInfo)
        {
            var bookList = _context.BookInfos.ToList();
            if (ModelState.IsValid)
            {
                
                bookInfo.BookId = FindMaxId(bookList);
                
                _context.Add(bookInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Catagory"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", bookInfo.Catagory);
            return View(bookInfo);
        }

        // GET: BookInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookInfo = await _context.BookInfos.FindAsync(id);
            if (bookInfo == null)
            {
                return NotFound();
            }
            ViewData["Catagory"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", bookInfo.Catagory);
            return View(bookInfo);
        }

        // POST: BookInfoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,BookName,AuthorName,CoAuthorName,Catagory,Edition,Publisher,PublishDate,Pages,Volume,IsbnNo,BookSelfNo,Location")] BookInfo bookInfo)
        {
            if (id != bookInfo.BookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookInfoExists(bookInfo.BookId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Catagory"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", bookInfo.Catagory);
            return View(bookInfo);
        }

        // GET: BookInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookInfo = await _context.BookInfos
                .Include(b => b.CatagoryNavigation)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (bookInfo == null)
            {
                return NotFound();
            }

            return View(bookInfo);
        }

        // POST: BookInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bookInfo = await _context.BookInfos.FindAsync(id);
            _context.BookInfos.Remove(bookInfo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookInfoExists(int id)
        {
            return _context.BookInfos.Any(e => e.BookId == id);
        }
        private int FindMaxId(List<BookInfo> list)
        {
            int maxId = int.MinValue;
            if (list.Count == 0)
            {
                maxId = 1;
            }
            else
            {
                var mId = list.Max(e => e.BookId);
                maxId = mId + 1;
            }
            return maxId;
        }
    }
}
