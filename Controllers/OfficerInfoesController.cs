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
    public class OfficerInfoesController : Controller
    {
        private readonly LIBRARYDbContext _context;

        public OfficerInfoesController(LIBRARYDbContext context)
        {
            _context = context;
        }

        // GET: OfficerInfoes
        public async Task<IActionResult> Index()
        {
            var lIBRARYDbContext = _context.OfficerInfos.Include(o => o.Designation).Include(o => o.Section);
            return View(await lIBRARYDbContext.ToListAsync());
        }

        // GET: OfficerInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officerInfo = await _context.OfficerInfos
                .Include(o => o.Designation)
                .Include(o => o.Section)
                .FirstOrDefaultAsync(m => m.OfficerId == id);
            if (officerInfo == null)
            {
                return NotFound();
            }

            return View(officerInfo);
        }

        // GET: OfficerInfoes/Create
        public IActionResult Create()
        {
            ViewData["DesignationId"] = new SelectList(_context.Designations, "DesignationId", "DesignationName");
            ViewData["SectionId"] = new SelectList(_context.Sections, "SectionId", "SectionName");
            return View();
        }

        // POST: OfficerInfoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OfficerId,OfficerName,DesignationId,SectionId,OfficerNid,PhoneNo")] OfficerInfo officerInfo)
        {
            var officerList = _context.OfficerInfos.ToList();
            if (ModelState.IsValid)
            {
                officerInfo.OfficerId = FindMaxId(officerList);

                _context.Add(officerInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DesignationId"] = new SelectList(_context.Designations, "DesignationId", "DesignationName", officerInfo.DesignationId);
            ViewData["SectionId"] = new SelectList(_context.Sections, "SectionId", "SectionName", officerInfo.SectionId);
            return View(officerInfo);
        }

        // GET: OfficerInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officerInfo = await _context.OfficerInfos.FindAsync(id);
            if (officerInfo == null)
            {
                return NotFound();
            }
            ViewData["DesignationId"] = new SelectList(_context.Designations, "DesignationId", "DesignationName", officerInfo.DesignationId);
            ViewData["SectionId"] = new SelectList(_context.Sections, "SectionId", "SectionName", officerInfo.SectionId);
            return View(officerInfo);
        }

        // POST: OfficerInfoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OfficerId,OfficerName,DesignationId,SectionId,OfficerNid,PhoneNo")] OfficerInfo officerInfo)
        {
            if (id != officerInfo.OfficerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(officerInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OfficerInfoExists(officerInfo.OfficerId))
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
            ViewData["DesignationId"] = new SelectList(_context.Designations, "DesignationId", "DesignationName", officerInfo.DesignationId);
            ViewData["SectionId"] = new SelectList(_context.Sections, "SectionId", "SectionName", officerInfo.SectionId);
            return View(officerInfo);
        }

        // GET: OfficerInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officerInfo = await _context.OfficerInfos
                .Include(o => o.Designation)
                .Include(o => o.Section)
                .FirstOrDefaultAsync(m => m.OfficerId == id);
            if (officerInfo == null)
            {
                return NotFound();
            }

            return View(officerInfo);
        }

        // POST: OfficerInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var officerInfo = await _context.OfficerInfos.FindAsync(id);
            _context.OfficerInfos.Remove(officerInfo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OfficerInfoExists(int id)
        {
            return _context.OfficerInfos.Any(e => e.OfficerId == id);
        }
        private int FindMaxId(List<OfficerInfo> list)
        {
            int maxId = int.MinValue;
            if (list.Count == 0)
            {
                maxId = 1;
            }
            else
            {
                var mId = list.Max(e => e.OfficerId);
                maxId = mId + 1;
            }
            return maxId;
        }
    }
}
