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
    public class BookReceivesController : Controller
    {
        private readonly LIBRARYDbContext _context;

        public BookReceivesController(LIBRARYDbContext context)
        {
            _context = context;
        }

        // GET: BookReceives
        public async Task<IActionResult> Index()
        {
            var lIBRARYDbContext = _context.BookReceives.Include(b => b.Book).Include(b => b.Issue).Include(b => b.Officer);
            return View(await lIBRARYDbContext.ToListAsync());
        }

        // GET: BookReceives/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReceive = await _context.BookReceives
                .Include(b => b.Book)
                .Include(b => b.Issue)
                .Include(b => b.Officer)
                .FirstOrDefaultAsync(m => m.ReceiveId == id);
            if (bookReceive == null)
            {
                return NotFound();
            }

            return View(bookReceive);
        }

        // GET: BookReceives/Create
        public IActionResult Create()
        {
           
            var issueinfo = (from i in _context.BookIssues
                             join b in _context.BookInfos on i.BookId equals b.BookId
                             
                             select new SelectListItem
                             {
                                 Text= "issue id-"+i.IssueId+"--book--" + b.BookName
                                + "--issue date--" +i.IssueDate,
                                 Value=i.IssueId.ToString()
                             }
                );
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookId");
            ViewData["IssueId"] = new SelectList(issueinfo, "Value", "Text");
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerId");
            return View();
        }

        // POST: BookReceives/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details," see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReceiveId,IssueId,BookId,OfficerId,ReceiverName,ReceiverDesignation,PhoneNo,ReceiveDate")] BookReceive bookReceive)
        {
            var receivelist = _context.BookReceives.ToList();
            if (ModelState.IsValid)
            {
                bookReceive.ReceiveId = FindMaxId(receivelist);
                _context.Add(bookReceive);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookId", bookReceive.BookId);
            ViewData["IssueId"] = new SelectList(_context.BookIssues, "IssueId", "IssueId", bookReceive.IssueId);
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerId", bookReceive.OfficerId);
            return View(bookReceive);
        }

        // GET: BookReceives/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReceive = await _context.BookReceives.FindAsync(id);
            if (bookReceive == null)
            {
                return NotFound();
            }
            var issueinfo = (from i in _context.BookIssues
                             join b in _context.BookInfos on i.BookId equals b.BookId

                             select new SelectListItem
                             {
                                 Text = "issue id-" + i.IssueId + "--book--" + b.BookName
                                + "--issue date--" + i.IssueDate,
                                 Value = i.IssueId.ToString()
                             }
                );
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookId", bookReceive.BookId);
            ViewData["IssueId"] = new SelectList(issueinfo, "Value", "Text");
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerId", bookReceive.OfficerId);
            return View(bookReceive);
        }

        // POST: BookReceives/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReceiveId,IssueId,BookId,OfficerId,ReceiverName,ReceiverDesignation,PhoneNo,ReceiveDate")] BookReceive bookReceive)
        {
            if (id != bookReceive.ReceiveId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookReceive);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookReceiveExists(bookReceive.ReceiveId))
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
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookId", bookReceive.BookId);
            ViewData["IssueId"] = new SelectList(_context.BookIssues, "IssueId", "IssueId", bookReceive.IssueId);
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerId", bookReceive.OfficerId);
            return View(bookReceive);
        }

        // GET: BookReceives/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReceive = await _context.BookReceives
                .Include(b => b.Book)
                .Include(b => b.Issue)
                .Include(b => b.Officer)
                .FirstOrDefaultAsync(m => m.ReceiveId == id);
            if (bookReceive == null)
            {
                return NotFound();
            }

            return View(bookReceive);
        }

        // POST: BookReceives/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bookReceive = await _context.BookReceives.FindAsync(id);
            _context.BookReceives.Remove(bookReceive);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookReceiveExists(int id)
        {
            return _context.BookReceives.Any(e => e.ReceiveId == id);
        }
        private int FindMaxId(List<BookReceive> list)
        {
            int maxId = int.MinValue;
            if (list.Count == 0)
            {
                maxId = 1;
            }
            else
            {
                var mId = list.Max(e => e.ReceiveId);
                maxId = mId + 1;
            }
            return maxId;
        }
    }
}
