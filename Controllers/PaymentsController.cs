
using FP_DormitoryManagement.System.Data;
using FP_DormitoryManagement.System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .Include(p => p.Resident)
                .Include(p => p.PaymentType)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var payment = await _context.Payments
                .Include(p => p.Resident)
                .Include(p => p.PaymentType)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? residentId)
        {
            var payment = new Payment
            {
                PaymentDate = DateOnly.FromDateTime(DateTime.Today),
                PaymentStatus = "Pending"
            };

            if (residentId.HasValue)
            {
                var resident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.ResidentId == residentId.Value);

                if (resident == null)
                    return NotFound();

                payment.ResidentId = resident.ResidentId;
            }

            await LoadDropdowns();

            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == payment.ResidentId);

            var paymentType = await _context.Paymenttypes
                .FirstOrDefaultAsync(p => p.PaymentTypeId == payment.PaymentTypeId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Pilih penghuni yang valid.");

            if (paymentType == null)
                ModelState.AddModelError("PaymentTypeId", "Pilih jenis pembayaran.");

            if (payment.Amount <= 0)
                ModelState.AddModelError("Amount", "Jumlah pembayaran harus lebih dari 0.");

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod))
                ModelState.AddModelError("PaymentMethod", "Metode pembayaran wajib diisi.");

            ModelState.Remove("Resident");
            ModelState.Remove("PaymentType");

            if (ModelState.IsValid)
            {
                payment.Resident = resident!;
                payment.PaymentType = paymentType!;
                payment.PaymentStatus ??= "Pending";

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Pembayaran berhasil ditambahkan!";

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(payment.ResidentId, payment.PaymentTypeId);

            return View(payment);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound();

            await LoadDropdowns(payment.ResidentId, payment.PaymentTypeId);

            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("PaymentId,ResidentId,PaymentTypeId,PaymentDate,Amount,PaymentMethod,PaymentStatus,Description")]
            Payment payment)
        {
            if (id != payment.PaymentId)
                return NotFound();

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.ResidentId == payment.ResidentId);

            var paymentType = await _context.Paymenttypes
                .FirstOrDefaultAsync(p => p.PaymentTypeId == payment.PaymentTypeId);

            if (resident == null)
                ModelState.AddModelError("ResidentId", "Pilih penghuni yang valid.");

            if (paymentType == null)
                ModelState.AddModelError("PaymentTypeId", "Pilih jenis pembayaran.");

            if (payment.Amount <= 0)
                ModelState.AddModelError("Amount", "Jumlah pembayaran harus lebih dari 0.");

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod))
                ModelState.AddModelError("PaymentMethod", "Metode pembayaran wajib diisi.");

            ModelState.Remove("Resident");
            ModelState.Remove("PaymentType");

            if (ModelState.IsValid)
            {
                var existingPayment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.PaymentId == id);

                if (existingPayment == null)
                    return NotFound();

                existingPayment.ResidentId = payment.ResidentId;
                existingPayment.PaymentTypeId = payment.PaymentTypeId;
                existingPayment.PaymentDate = payment.PaymentDate;
                existingPayment.Amount = payment.Amount;
                existingPayment.PaymentMethod = payment.PaymentMethod;
                existingPayment.PaymentStatus = payment.PaymentStatus;
                existingPayment.Description = payment.Description;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Data pembayaran berhasil diperbarui!";

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(payment.ResidentId, payment.PaymentTypeId);

            return View(payment);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var payment = await _context.Payments
                .Include(p => p.Resident)
                .Include(p => p.PaymentType)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound();

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Data pembayaran berhasil dihapus!";

            return RedirectToAction(nameof(Index));
        }
        private async Task LoadDropdowns(
            int? selectedResident = null,
            int? selectedPaymentType = null)
        {
            var residents = await _context.Residents
                .OrderBy(r => r.FullName)
                .ToListAsync();

            var paymentTypes = await _context.Paymenttypes
                .OrderBy(p => p.TypeName)
                .ToListAsync();

            ViewBag.ResidentId = new SelectList(
                residents,
                "ResidentId",
                "FullName",
                selectedResident
            );

            ViewBag.PaymentTypeId = new SelectList(
                paymentTypes,
                "PaymentTypeId",
                "TypeName",
                selectedPaymentType
            );
        }
    }
}
