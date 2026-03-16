using Microsoft.AspNetCore.Mvc;
using MedicineAPI.Models;
using System;
using System.Linq;

namespace MedicineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicineController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MedicineController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("expiring")]
        public IActionResult GetExpiringMedicines()
        {
            var limitDate = DateTime.Today.AddDays(30);

            var medicines = _context.Medicines
                .Where(m => m.ExpiryDate <= limitDate)
                .Select(m => new
                {
                    m.MedicineId,
                    m.MedicineName,
                    m.ExpiryDate,
                    m.Quantity
                })
                .ToList();

            return Ok(medicines);
        }
    }
}