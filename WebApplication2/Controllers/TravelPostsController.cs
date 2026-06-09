using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class TravelPostsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TravelPostsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TravelPosts
        public async Task<IActionResult> Index()
        {
            return View(await _context.TravelPosts.ToListAsync());
        }

        // GET: TravelPosts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPost = await _context.TravelPosts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelPost == null)
            {
                return NotFound();
            }

            return View(travelPost);
        }

        // GET: TravelPosts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TravelPosts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Location,Description")] TravelPost travelPost)
        {
            if (ModelState.IsValid)
            {
                _context.Add(travelPost);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(travelPost);
        }

        // GET: TravelPosts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPost = await _context.TravelPosts.FindAsync(id);
            if (travelPost == null)
            {
                return NotFound();
            }
            return View(travelPost);
        }

        // POST: TravelPosts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Location,Description")] TravelPost travelPost)
        {
            if (id != travelPost.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(travelPost);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TravelPostExists(travelPost.Id))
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
            return View(travelPost);
        }

        // GET: TravelPosts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPost = await _context.TravelPosts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelPost == null)
            {
                return NotFound();
            }

            return View(travelPost);
        }

        // POST: TravelPosts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var travelPost = await _context.TravelPosts.FindAsync(id);
            if (travelPost != null)
            {
                _context.TravelPosts.Remove(travelPost);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TravelPostExists(int id)
        {
            return _context.TravelPosts.Any(e => e.Id == id);
        }
    }
}
