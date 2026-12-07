using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FP_DormitoryManagement.System.Models;
using FP_DormitoryManagement.System.Data;

namespace FP_DormitoryManagement.System.Controllers
{
    public class ResidentsController : Controller
    {

        private readonly ApplicationDbContext _context;

        public ResidentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index(string searchTerm)
        {
            var query = _context.Residents
                .Include(r => r.Complaints)
                .Include(r => r.Payments)
                .Include(r => r.Roomassignments)
                .Include(r => r.Visitors)
                .AsQueryable();

            
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(r =>
                    r.FullName.Contains(searchTerm) ||
                    r.StudentId.Contains(searchTerm) ||
                    (r.Email ?? "").Contains(searchTerm) ||
                    (r.PhoneNumber ?? "").Contains(searchTerm) ||
                    (r.Gender ?? "").Contains(searchTerm) ||
                    (r.Status ?? "").Contains(searchTerm)
                );
            }

            ViewBag.SearchTerm = searchTerm;

            var residents = await query
                .OrderBy(r => r.FullName)
                .ToListAsync();

            return View(residents);
        }


        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents
                .Include(r => r.Complaints)
                .Include(r => r.Payments)
                    .ThenInclude(p => p.PaymentType)
                .Include(r => r.Roomassignments)
                    .ThenInclude(a => a.Room)
                .Include(r => r.Visitors)
                .FirstOrDefaultAsync(r => r.ResidentId == id);

            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ResidentId,FullName,StudentId,Gender,PhoneNumber,Email,Address,JoinDate,Status")]
        Resident resident)
        {
            if (ModelState.IsValid)
            {
                _context.Residents.Add(resident);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(resident);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents.FindAsync(id);

            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int? id,
            [Bind("ResidentId,FullName,StudentId,Gender,PhoneNumber,Email,Address,JoinDate,Status")]
        Resident resident)
        {
            if (id != resident.ResidentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(resident);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResidentExists(resident.ResidentId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(resident);
        }

        // GET: Residents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == id);

            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        // POST: Residents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents.FindAsync(id);

            if (resident == null)
            {
                return NotFound();
            }

            _context.Residents.Remove(resident);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ResidentExists(int id)
        {
            return _context.Residents.Any(r => r.ResidentId == id);
        }
    }
}