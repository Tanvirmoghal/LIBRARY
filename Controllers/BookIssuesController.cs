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
    public class BookIssuesController : Controller
    {
        private readonly LIBRARYDbContext _context;

        public BookIssuesController(LIBRARYDbContext context)
        {
            _context = context;
        }

        // GET: BookIssues
        public IActionResult Index()
        {
            var lIBRARYDbContext = _context.BookIssues.Include(b => b.Book).Include(b => b.Officer);
            //var list = from b in _context.BookReceives select b.IssueId;
            //var IssueList =_context.BookIssues.Include(w=>w.IssueId !=list)
            var query = from c in _context.BookIssues
                        where !(from o in _context.BookReceives
                        select o.IssueId) .Contains(c.IssueId)
                        select c;
            return View( query.ToList());
            //return View(await lIBRARYDbContext.ToListAsync());
        }

        // GET: BookIssues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookIssue = await _context.BookIssues
                .Include(b => b.Book)
                .Include(b => b.Officer)
                .FirstOrDefaultAsync(m => m.IssueId == id);
            if (bookIssue == null)
            {
                return NotFound();
            }

            return View(bookIssue);
        }

        // GET: BookIssues/Create
        public IActionResult Create()
        {
            var OfficerInfo = (from o in _context.OfficerInfos
                               join d in _context.Designations on o.DesignationId equals d.DesignationId
                               join s in _context.Sections on o.SectionId equals s.SectionId
                               select new SelectListItem
                               {
                                   Text = o.OfficerName + " -- Des-" + d.DesignationName + "-- Sec-" + s.SectionName,
                                   Value =o.OfficerId.ToString()
                               });
            var bookinfo = (from b in _context.BookInfos
                            join c in _context.Categories on b.Catagory equals c.CategoryId
                            select new SelectListItem
                            {
                                Text = b.BookName + "--- " + b.AuthorName + "--- " + b.Catagory + "---" + b.Edition,
                                Value = b.BookId.ToString()
                            });

            ViewData["BookId"] = new SelectList(bookinfo, "Value", "Text");
            ViewData["OfficerId"] = new SelectList(OfficerInfo, "Value", "Text");
            return View();
        }

        // POST: BookIssues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IssueId,BookId,IssueDate,OfficerId,ReturnDate")] BookIssue bookIssue)
        {
            var issueList = _context.BookIssues.ToList();
            if (ModelState.IsValid)
            {
                bookIssue.IssueId = FindMaxId(issueList);
                _context.Add(bookIssue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName", bookIssue.BookId);
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerName", bookIssue.OfficerId);
            return View(bookIssue);
        }

        // GET: BookIssues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookIssue = await _context.BookIssues.FindAsync(id);
            if (bookIssue == null)
            {
                return NotFound();
            }
            var OfficerInfo = (from o in _context.OfficerInfos
                               join d in _context.Designations on o.DesignationId equals d.DesignationId
                               join s in _context.Sections on o.SectionId equals s.SectionId
                               select new SelectListItem
                               {
                                   Text = o.OfficerName + " -- Des-" + d.DesignationName + "-- Sec-" + s.SectionName,
                                   Value = o.OfficerId.ToString()
                               });
            var bookinfo = (from b in _context.BookInfos
                            join c in _context.Categories on b.Catagory equals c.CategoryId
                            select new SelectListItem
                            {
                                Text = b.BookName + "--- " + b.AuthorName + "--- " + b.Catagory + "---" + b.Edition,
                                Value = b.BookId.ToString()
                            });
            ViewData["BookId"] = new SelectList(bookinfo, "Value", "Text", bookIssue.BookId);
            ViewData["OfficerId"] = new SelectList(OfficerInfo, "Value", "Text", bookIssue.OfficerId);
            return View(bookIssue);
        }

        // POST: BookIssues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IssueId,BookId,IssueDate,OfficerId,ReturnDate")] BookIssue bookIssue)
        {
            if (id != bookIssue.IssueId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookIssue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookIssueExists(bookIssue.IssueId))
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
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName", bookIssue.BookId);
            ViewData["OfficerId"] = new SelectList(_context.OfficerInfos, "OfficerId", "OfficerName", bookIssue.OfficerId);
            return View(bookIssue);
        }

        // GET: BookIssues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookIssue = await _context.BookIssues
                .Include(b => b.Book)
                .Include(b => b.Officer)
                .FirstOrDefaultAsync(m => m.IssueId == id);
            if (bookIssue == null)
            {
                return NotFound();
            }

            return View(bookIssue);
        }

        // POST: BookIssues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bookIssue = await _context.BookIssues.FindAsync(id);
            _context.BookIssues.Remove(bookIssue);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookIssueExists(int id)
        {
            return _context.BookIssues.Any(e => e.IssueId == id);
        }

        private int FindMaxId(List<BookIssue> list)
        {
            int maxId = int.MinValue;
            if (list.Count == 0)
            {
                maxId = Convert.ToInt32(DateTime.Now.Year+"00001");
            }
            else
            {
                var mId = list.Max(e => e.IssueId);
                maxId = mId + 1;
            }
            return maxId;
        }
    }
}
