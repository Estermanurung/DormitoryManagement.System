
using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    [ApiController]
    [Route("api/residents")]
    public class ResidentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ResidentsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetResidents()
        {
            var residents = await _context.Residents
                .Select(r => new
                {
                    r.ResidentId,
                    r.FullName,
                    r.StudentId,
                    r.Gender,
                    r.PhoneNumber,
                    r.Email,
                    r.Address,
                    r.JoinDate,
                    r.Status
                })
                .ToListAsync();

            return Ok(residents);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetResident(int id)
        {
            var resident = await _context.Residents
                .Where(r => r.ResidentId == id)
                .Select(r => new
                {
                    r.ResidentId,
                    r.FullName,
                    r.StudentId,
                    r.Gender,
                    r.PhoneNumber,
                    r.Email,
                    r.Address,
                    r.JoinDate,
                    r.Status
                })
                .FirstOrDefaultAsync();

            if (resident == null)
            {
                return NotFound(new
                {
                    message = "Resident tidak ditemukan."
                });
            }

            return Ok(resident);
        }

        
        [HttpPost]
        public async Task<IActionResult> CreateResident(Resident resident)
        {
            var newResident = new Resident
            {
                FullName = resident.FullName,
                StudentId = resident.StudentId,
                Gender = resident.Gender,
                PhoneNumber = resident.PhoneNumber,
                Email = resident.Email,
                Address = resident.Address,
                JoinDate = resident.JoinDate,
                Status = resident.Status
            };

            _context.Residents.Add(newResident);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetResident),
                new { id = newResident.ResidentId },
                new
                {
                    message = "Resident berhasil ditambahkan.",
                    newResident.ResidentId,
                    newResident.FullName
                });
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResident(
            int id,
            Resident resident)
        {
            var existingResident = await _context.Residents
                .FindAsync(id);

            if (existingResident == null)
            {
                return NotFound(new
                {
                    message = "Resident tidak ditemukan."
                });
            }

            existingResident.FullName = resident.FullName;
            existingResident.StudentId = resident.StudentId;
            existingResident.Gender = resident.Gender;
            existingResident.PhoneNumber = resident.PhoneNumber;
            existingResident.Email = resident.Email;
            existingResident.Address = resident.Address;
            existingResident.JoinDate = resident.JoinDate;
            existingResident.Status = resident.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Resident berhasil diperbarui."
            });
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResident(int id)
        {
            var resident = await _context.Residents
                .FindAsync(id);

            if (resident == null)
            {
                return NotFound(new
                {
                    message = "Resident tidak ditemukan."
                });
            }

            _context.Residents.Remove(resident);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Resident berhasil dihapus."
            });
        }
    }
}
