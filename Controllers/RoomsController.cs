
using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            return View(rooms);
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // GET: Rooms/Create
        public async Task<IActionResult> Create()
        {
            await LoadRoomTypes();
            return View();
        }

        // POST: Rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            ModelState.Remove("RoomType");
            ModelState.Remove("Roomassignments");

            if (ModelState.IsValid)
            {
                _context.Rooms.Add(room);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // POST: Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.RoomId)
                return NotFound();

            ModelState.Remove("RoomType");
            ModelState.Remove("Roomassignments");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Rooms.Update(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Rooms.AnyAsync(
                        r => r.RoomId == room.RoomId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            if (await _context.Roomassignments
                .AnyAsync(a => a.RoomId == id))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kamar tidak dapat dihapus karena masih memiliki data penempatan penghuni."
                );

                var roomWithType = await _context.Rooms
                    .Include(r => r.RoomType)
                    .FirstAsync(r => r.RoomId == id);

                return View("Delete", roomWithType);
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Dropdown Room Type
        private async Task LoadRoomTypes(int? selectedId = null)
        {
            var roomTypes = await _context.Roomtypes
                .ToListAsync();

            ViewBag.RoomTypeId = new SelectList(
                roomTypes,
                "RoomTypeId",
                "TypeName",
                selectedId
            );
        }
    }
}
