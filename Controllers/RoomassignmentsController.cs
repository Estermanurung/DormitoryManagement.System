using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    public class RoomassignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomassignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roomassignments
        public async Task<IActionResult> Index()
        {
            var assignments = await _context.Roomassignments
                .Include(a => a.Resident)
                .Include(a => a.Room)
                    .ThenInclude(r => r.RoomType)
                .ToListAsync();

            return View(assignments);
        }

        // GET: Roomassignments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var assignment = await _context.Roomassignments
                .Include(a => a.Resident)
                .Include(a => a.Room)
                    .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (assignment == null)
                return NotFound();

            return View(assignment);
        }

        // GET: Roomassignments/Create
        public async Task<IActionResult> Create(int? residentId)
        {
            var assignment = new Roomassignment
            {
                CheckInDate = DateOnly.FromDateTime(DateTime.Today),
                Status = "Active"
            };

            if (residentId.HasValue)
            {
                var resident = await _context.Residents
                    .FirstOrDefaultAsync(r =>
                        r.ResidentId == residentId.Value);

                if (resident == null)
                    return NotFound();

                assignment.ResidentId = resident.ResidentId;
            }

            await LoadDropdowns(
                assignment.ResidentId,
                assignment.RoomId
            );

            return View(assignment);
        }

        // POST: Roomassignments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Roomassignment assignment)
        {
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r =>
                    r.ResidentId == assignment.ResidentId);

            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.RoomId == assignment.RoomId);

            if (resident == null)
            {
                ModelState.AddModelError(
                    "ResidentId",
                    "Resident tidak ditemukan."
                );
            }
            else
            {
                assignment.Resident = resident;
            }

            if (room == null)
            {
                ModelState.AddModelError(
                    "RoomId",
                    "Room tidak ditemukan."
                );
            }
            else
            {
                assignment.Room = room;
            }

            // Relasi dipilih melalui ResidentId dan RoomId
            ModelState.Remove("Resident");
            ModelState.Remove("Room");

            if (ModelState.IsValid)
            {
                _context.Roomassignments.Add(assignment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                assignment.ResidentId,
                assignment.RoomId
            );

            return View(assignment);
        }

        // GET: Roomassignments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var assignment = await _context.Roomassignments
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (assignment == null)
                return NotFound();

            await LoadDropdowns(
                assignment.ResidentId,
                assignment.RoomId
            );

            return View(assignment);
        }

        // POST: Roomassignments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("AssignmentId,ResidentId,RoomId,CheckInDate,CheckOutDate,Status")]
            Roomassignment assignment)
        {
            if (id != assignment.AssignmentId)
                return NotFound();

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r =>
                    r.ResidentId == assignment.ResidentId);

            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.RoomId == assignment.RoomId);

            if (resident == null)
            {
                ModelState.AddModelError(
                    "ResidentId",
                    "Resident tidak ditemukan."
                );
            }
            else
            {
                assignment.Resident = resident;
            }

            if (room == null)
            {
                ModelState.AddModelError(
                    "RoomId",
                    "Room tidak ditemukan."
                );
            }
            else
            {
                assignment.Room = room;
            }

            ModelState.Remove("Resident");
            ModelState.Remove("Room");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Roomassignments.Update(assignment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await AssignmentExists(assignment.AssignmentId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                assignment.ResidentId,
                assignment.RoomId
            );

            return View(assignment);
        }

        // GET: Roomassignments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var assignment = await _context.Roomassignments
                .Include(a => a.Resident)
                .Include(a => a.Room)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (assignment == null)
                return NotFound();

            return View(assignment);
        }

        // POST: Roomassignments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var assignment = await _context.Roomassignments
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (assignment == null)
                return NotFound();

            _context.Roomassignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Mengisi dropdown Resident dan Room
        private async Task LoadDropdowns(
            int? selectedResidentId = null,
            int? selectedRoomId = null)
        {
            var residents = await _context.Residents
                .OrderBy(r => r.FullName)
                .ToListAsync();

            var rooms = await _context.Rooms
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            ViewBag.ResidentId = new SelectList(
                residents,
                "ResidentId",
                "FullName",
                selectedResidentId
            );

            ViewBag.RoomId = new SelectList(
                rooms,
                "RoomId",
                "RoomNumber",
                selectedRoomId
            );
        }

        private async Task<bool> AssignmentExists(int id)
        {
            return await _context.Roomassignments
                .AnyAsync(a => a.AssignmentId == id);
        }
    }
}