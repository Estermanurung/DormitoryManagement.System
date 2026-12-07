using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FP_DormitoryManagement.System.Data;

namespace FP_DormitoryManagement.System.Controllers
{
    public class DatabaseTestController : Controller

    {
        private readonly ApplicationDbContext _context;

            public DatabaseTestController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            bool connected = await _context.Database.CanConnectAsync();
            if (connected)
            {
                return Content("SUCCESS! ASP.NET Core MVC berhasil terhubung ke MariaDB dormitory_db.");
            }
            return Content("Gagal terhubung ke database.");
        }
    }
}
