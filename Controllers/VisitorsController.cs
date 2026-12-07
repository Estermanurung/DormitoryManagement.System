
using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    public class VisitorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // INDEX
        // =====================================
        public async Task<IActionResult> Index()
        {
            var visitors = await _context.Visitors
                .Include(v => v.Resident)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync();

            return View(visitors);
        }

        // =====================================
        // DETAILS
        // =====================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var visitor = await _context.Visitors
                .Include(v => v.Resident)
                .FirstOrDefaultAsync(v => v.VisitorsId == id);

            if (visitor == null)
                return NotFound();

            return View(visitor);
        }

        // =====================================
        // CREATE GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Create(int? residentId)
        {
            var visitor = new Visitor
            {
                VisitDate = DateOnly.FromDateTime(DateTime.Today),
                CheckInTime = TimeOnly.FromDateTime(DateTime.Now),
                CheckOutTime = TimeOnly.FromDateTime(DateTime.Now)
            };

            if (residentId.HasValue)
            {
                var resident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.ResidentId == residentId.Value);

                if (resident == null)
                    return NotFound();

                visitor.ResidentId = resident.ResidentId;
            }

            await LoadResidents(visitor.ResidentId);

            return View(visitor);
        }

        // =====================================
        // CREATE POST
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Visitor visitor)
        {
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == visitor.ResidentId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Resident tidak ditemukan.");

            if (visitor.CheckOutTime < visitor.CheckInTime)
                ModelState.AddModelError("CheckOutTime",
                    "Waktu keluar tidak boleh lebih awal dari waktu masuk.");

            ModelState.Remove("Resident");

            if (ModelState.IsValid)
            {
                visitor.Resident = resident!;

                _context.Visitors.Add(visitor);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Visitor berhasil ditambahkan!";

                return RedirectToAction(nameof(Index));
            }

            await LoadResidents(visitor.ResidentId);
            return View(visitor);
        }

        // =====================================
        // EDIT GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(v => v.VisitorsId == id);

            if (visitor == null)
                return NotFound();

            await LoadResidents(visitor.ResidentId);

            return View(visitor);
        }

        // =====================================
        // EDIT POST
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("VisitorsId,ResidentId,VisitorsName,Relationship,PhoneNumber,VisitDate,CheckInTime,CheckOutTime,Purpose")]
            Visitor visitor)
        {
            if (id != visitor.VisitorsId)
                return NotFound();

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == visitor.ResidentId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Resident tidak ditemukan.");

            if (visitor.CheckOutTime < visitor.CheckInTime)
                ModelState.AddModelError("CheckOutTime",
                    "Waktu keluar tidak boleh lebih awal dari waktu masuk.");

            ModelState.Remove("Resident");

            if (ModelState.IsValid)
            {
                var existing = await _context.Visitors
                    .FirstOrDefaultAsync(v => v.VisitorsId == id);

                if (existing == null)
                    return NotFound();

                existing.ResidentId = visitor.ResidentId;
                existing.VisitorsName = visitor.VisitorsName;
                existing.Relationship = visitor.Relationship;
                existing.PhoneNumber = visitor.PhoneNumber;
                existing.VisitDate = visitor.VisitDate;
                existing.CheckInTime = visitor.CheckInTime;
                existing.CheckOutTime = visitor.CheckOutTime;
                existing.Purpose = visitor.Purpose;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Data visitor berhasil diperbarui!";

                return RedirectToAction(nameof(Index));
            }

            await LoadResidents(visitor.ResidentId);
            return View(visitor);
        }

        // =====================================
        // DELETE GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var visitor = await _context.Visitors
                .Include(v => v.Resident)
                .FirstOrDefaultAsync(v => v.VisitorsId == id);

            if (visitor == null)
                return NotFound();

            return View(visitor);
        }

        // =====================================
        // DELETE POST
        // =====================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(v => v.VisitorsId == id);

            if (visitor == null)
                return NotFound();

            _context.Visitors.Remove(visitor);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Data visitor berhasil dihapus!";

            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // DROPDOWN RESIDENT
        // =====================================
        private async Task LoadResidents(int? selectedId = null)
        {
            var residents = await _context.Residents
                .OrderBy(r => r.FullName)
                .ToListAsync();

            ViewBag.ResidentId = new SelectList(
                residents,
                "ResidentId",
                "FullName",
                selectedId
            );
        }
    }
}
