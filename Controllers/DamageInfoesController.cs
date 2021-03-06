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
    public class DamageInfoesController : Controller
    {
        private readonly LIBRARYDbContext _context;

        public DamageInfoesController(LIBRARYDbContext context)
        {
            _context = context;
        }

        // GET: DamageInfoes
        public async Task<IActionResult> Index()
        {
            var lIBRARYDbContext = _context.DamageInfos.Include(d => d.Book);
            return View(await lIBRARYDbContext.ToListAsync());
        }

        // GET: DamageInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var damageInfo = await _context.DamageInfos
                .Include(d => d.Book)
                .FirstOrDefaultAsync(m => m.DamageId == id);
            if (damageInfo == null)
            {
                return NotFound();
            }

            return View(damageInfo);
        }

        // GET: DamageInfoes/Create
        public IActionResult Create()
        {
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName");
            return View();
        }

        // POST: DamageInfoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DamageId,BookId,DamageQuantity,DamageDate,Remarks")] DamageInfo damageInfo)
        {
            var damagelist = _context.DamageInfos.ToList();
            if (ModelState.IsValid)
            {

                damageInfo.DamageId = FindMaxId(damagelist);
                _context.Add(damageInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName", damageInfo.BookId);
            return View(damageInfo);
        }

        // GET: DamageInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var damageInfo = await _context.DamageInfos.FindAsync(id);
            if (damageInfo == null)
            {
                return NotFound();
            }
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName", damageInfo.BookId);
            return View(damageInfo);
        }

        // POST: DamageInfoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DamageId,BookId,DamageQuantity,DamageDate,Remarks")] DamageInfo damageInfo)
        {
            if (id != damageInfo.DamageId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(damageInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DamageInfoExists(damageInfo.DamageId))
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
            ViewData["BookId"] = new SelectList(_context.BookInfos, "BookId", "BookName", damageInfo.BookId);
            return View(damageInfo);
        }

        // GET: DamageInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var damageInfo = await _context.DamageInfos
                .Include(d => d.Book)
                .FirstOrDefaultAsync(m => m.DamageId == id);
            if (damageInfo == null)
            {
                return NotFound();
            }

            return View(damageInfo);
        }

        // POST: DamageInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var damageInfo = await _context.DamageInfos.FindAsync(id);
            _context.DamageInfos.Remove(damageInfo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DamageInfoExists(int id)
        {
            return _context.DamageInfos.Any(e => e.DamageId == id);
        }
        private int FindMaxId(List<DamageInfo> list)
        {
            int maxId = int.MinValue;
            if (list.Count == 0)
            {
                maxId = 1;
            }
            else
            {
                var mId = list.Max(e => e.DamageId);
                maxId = mId + 1;
            }
            return maxId;
        }
    }
}
