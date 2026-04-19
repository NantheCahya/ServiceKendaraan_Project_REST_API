using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceKendaraan.Data;
using ServiceKendaraan.Models;

namespace ServiceKendaraan.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Services
                .Include(s => s.Vehicle)
                .ThenInclude(v => v.Customer)
                .ToListAsync();

            return Ok(new { status = "success", data });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Services
                .Include(s => s.Vehicle)
                .ThenInclude(v => v.Customer)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            return Ok(new { status = "success", data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Service service)
        {
            var vehicleExists = await _context.Vehicles.AnyAsync(v => v.Id == service.VehicleId);

            if (!vehicleExists)
                return BadRequest(new { status = "error", message = "Vehicle tidak ditemukan" });

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = service });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Service service)
        {
            var existing = await _context.Services.FindAsync(id);

            if (existing == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            existing.ServiceDate = service.ServiceDate;
            existing.Description = service.Description;
            existing.Cost = service.Cost;
            existing.VehicleId = service.VehicleId;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = existing });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Services.FindAsync(id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            _context.Services.Remove(data);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", message = "Data berhasil dihapus" });
        }
    }
}