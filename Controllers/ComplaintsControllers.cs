
using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    public class ComplaintsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComplaintsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // INDEX
        // =====================================
        public async Task<IActionResult> Index()
        {
            var complaints = await _context.Complaints
                .Include(c => c.Resident)
                .OrderByDescending(c => c.ComplaintDate)
                .ToListAsync();

            return View(complaints);
        }

        // =====================================
        // DETAILS
        // =====================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var complaint = await _context.Complaints
                .Include(c => c.Resident)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }

        // =====================================
        // CREATE GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadResidents();

            var complaint = new Complaint
            {
                ComplaintDate = DateTime.Now,
                Status = "Pending"
            };

            return View(complaint);
        }

        // =====================================
        // CREATE POST
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Complaint complaint)
        {
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == complaint.ResidentId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Pilih penghuni yang valid.");

            ModelState.Remove("Resident");

            if (ModelState.IsValid)
            {
                complaint.Resident = resident!;
                complaint.ComplaintDate ??= DateTime.Now;
                complaint.Status ??= "Pending";

                _context.Complaints.Add(complaint);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Complaint berhasil ditambahkan!";

                return RedirectToAction(nameof(Index));
            }

            await LoadResidents(complaint.ResidentId);
            return View(complaint);
        }

        // =====================================
        // EDIT GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            await LoadResidents(complaint.ResidentId);

            return View(complaint);
        }

        // =====================================
        // EDIT POST
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Complaint complaint)
        {
            if (id != complaint.ComplaintId)
                return NotFound();

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == complaint.ResidentId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Pilih penghuni yang valid.");

            ModelState.Remove("Resident");

            if (ModelState.IsValid)
            {
                var existing = await _context.Complaints
                    .FirstOrDefaultAsync(c => c.ComplaintId == id);

                if (existing == null)
                    return NotFound();

                existing.ResidentId = complaint.ResidentId;
                existing.ComplaintTitle = complaint.ComplaintTitle;
                existing.ComplaintDescription = complaint.ComplaintDescription;
                existing.ComplaintDate = complaint.ComplaintDate;
                existing.Status = complaint.Status;
                existing.AdminResponse = complaint.AdminResponse;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Complaint berhasil diperbarui!";

                return RedirectToAction(nameof(Index));
            }

            await LoadResidents(complaint.ResidentId);
            return View(complaint);
        }

        // =====================================
        // DELETE GET
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var complaint = await _context.Complaints
                .Include(c => c.Resident)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            _context.Complaints.Remove(complaint);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Complaint berhasil dihapus!";

            return RedirectToAction(nameof(Index));
        }

        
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
